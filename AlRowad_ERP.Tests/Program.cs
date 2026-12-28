using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Entities;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Core.Security;
using AlRowad_ERP.Models;
using AlRowad_ERP.Services;
using System;
using System.Collections.Generic;
using System.IO;

namespace AlRowad_ERP.Tests
{
    internal static class Program
    {
        private static int _passed = 0;
        private static int _failed = 0;

        private static int Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== AlRowad_ERP Core Engine Unit Tests ===");

            var tests = new List<(string Name, Action Body)>
            {
                // PasswordHasher tests
                ("PasswordHasher: Hash & Verify valid password", TestPasswordHashAndVerify),
                ("PasswordHasher: Single-char local password supported", TestPasswordSingleChar),
                ("PasswordHasher: Wrong password rejected", TestPasswordWrongRejected),
                ("PasswordHasher: Random salt produces distinct hashes", TestPasswordDistinctSalts),
                ("PasswordHasher: Legacy plaintext accepted with needsRehash=true", TestPasswordLegacyUpgrade),
                ("PasswordHasher: Lower iteration hash triggers needsRehash=true", TestPasswordLowIterationRehash),
                ("PasswordHasher: Malformed hash safely rejected", TestPasswordMalformedRejected),

                // CurrencyTafqeetHelper tests
                ("Tafqeet: Zero returns صفر ريال", TestTafqeetZero),
                ("Tafqeet: Whole number formatting", TestTafqeetWholeNumber),
                ("Tafqeet: Fraction rounding overflow fixed (10.996 -> 11)", TestTafqeetRoundingOverflow),
                ("Tafqeet: Tiny value rounding to zero (0.001 -> صفر)", TestTafqeetTinyRoundsToZero),
                ("Tafqeet: Negative amount uses absolute value", TestTafqeetNegative),
                ("Tafqeet: Thousands and millions", TestTafqeetLargeNumbers),

                // MarketerLinePricingEngine tests
                ("Pricing: NetQuantity clamps countDiscount cleanly", TestPricingNetQuantityClamp),
                ("Pricing: CalculateFromUnitPrice applies percent deductions", TestPricingFromUnitPrice),
                ("Pricing: CalculateFromGrossTotal preserves exact gross & 4-dec unit price", TestPricingFromGrossTotal),
                ("Pricing: CalculateFromGrossTotal with zero netQty returns zeros", TestPricingFromGrossTotalZeroQty),
                ("Pricing: CalculateFromNetAmount reverses percentage deductions accurately", TestPricingFromNetAmountReverse),
                ("Pricing: RecalculateNetWithManualDeductions floors negative net at 0", TestPricingManualDeductionsFloor),
                ("Pricing: IsFractionalLaffaPrice distinguishes exact vs repeating", TestPricingIsFractional),

                // SystemSettingsHelper & ScreenPermissionAttribute tests
                ("Settings: ClampDecimals enforces 0..6 range", TestSettingsClamp),
                ("Settings: GetFormatString & GetGridFormat for 0, 2, 4 decimals", TestSettingsFormatStrings),
                ("Settings: ApplySettings updates all module decimal categories safely", TestSettingsApply),
                ("Settings: ApplySettings ignores invalid text and keeps fallback", TestSettingsApplyInvalidIgnored),
                ("Settings: Round & Format honor category decimal precision", TestSettingsRoundAndFormat),
                ("Permissions: ScreenPermissionAttribute stores module, name, and sort order", TestScreenPermissionAttribute),

                // UserSession permission engine tests
                ("UserSession: SuperAdmin always has all permissions", TestSessionSuperAdminBypass),
                ("UserSession: Standard user checks View/Add/Edit/Delete/Print individually", TestSessionStandardUserActions),
                ("UserSession: Permission lookup is case-insensitive", TestSessionCaseInsensitive),
                ("UserSession: Switching user clears previous user permissions", TestSessionSwitchClearsOld),
                ("UserSession: ClearSession revokes all permissions", TestSessionClearRevokesAll),

                // ErrorCatalog tests
                ("ErrorCatalog: Maps known SQL error numbers to friendly Arabic codes", TestErrorCatalogSqlNumbers),
                ("ErrorCatalog: Maps unknown SQL error number with fallback code", TestErrorCatalogUnknownSqlNumber),
                ("ErrorCatalog: Maps DataGridView.DataError and Image ArgumentException to ERR-UI-001", TestErrorCatalogUiAndImage),
                ("ErrorCatalog: Maps IO, Auth, Format, Overflow, null, and inner exceptions", TestErrorCatalogExceptions),
                ("ErrorCatalog: FormatUserMessage includes error code label", TestErrorCatalogFormatMessage),

                // QuickScreenNavigationService tests
                ("QuickNav: Logged-out session returns empty list", TestQuickNavLoggedOutReturnsEmpty),
                ("QuickNav: FilterByPermission blocks unauthorized and dev/internal forms", TestQuickNavPermissionAndBlockedFilter),
                ("QuickNav: GetModuleOptions returns distinct sorted Arabic modules with All", TestQuickNavModuleOptions),
                ("QuickNav: FilterScreens filters by module and Arabic/English search text", TestQuickNavSearchAndModuleFilter),

                // VendorRestoreGuard tests
                ("VendorRestoreGuard: IsValidPbkdf2Hash accepts valid PBKDF2 and rejects plaintext/malformed", TestVendorHashValidation),
                ("VendorRestoreGuard: Unconfigured hash fails closed", TestVendorUnconfiguredFailsClosed),
                ("VendorRestoreGuard: Active lockout blocks even valid credentials", TestVendorLockoutBlocks),
                ("VendorRestoreGuard: Wrong or mismatched DB name rejected without incrementing password failures", TestVendorWrongDbName),
                ("VendorRestoreGuard: Empty or wrong password decrements attempts and locks on 3rd failure", TestVendorWrongPasswordAndLockoutMessage),
                ("VendorRestoreGuard: Exact DB name (case-insensitive) and valid password succeed", TestVendorValidConfirmation),
                ("VendorRestoreGuard: ValidateVendorLogin enforces fail-closed, lockout, and valid password", TestVendorLoginValidation),
                ("VendorRestoreGuard: Session lockout counters register 3rd failure and reset cleanly", TestVendorSessionLockout),
                ("QuickNav: Vendor maintenance forms are permanently blocked", TestQuickNavBlocksVendorForms),
            };

            foreach (var (name, body) in tests)
            {
                try
                {
                    body();
                    _passed++;
                    Console.WriteLine($"[PASS] {name}");
                }
                catch (Exception ex)
                {
                    _failed++;
                    Console.WriteLine($"[FAIL] {name} -> {ex.Message}");
                }
            }

            Console.WriteLine($"\nSummary: {_passed} passed, {_failed} failed.");
            return _failed == 0 ? 0 : 1;
        }

        #region PasswordHasher Tests

        private static void TestPasswordHashAndVerify()
        {
            string hash = PasswordHasher.HashPassword("AlRowad@2026");
            AssertTrue(hash.StartsWith("PBKDF2$100000$", StringComparison.Ordinal), "Expected PBKDF2$100000$ prefix");
            AssertTrue(hash.Length <= 255, "Hash must fit in NVARCHAR(255)");
            AssertTrue(PasswordHasher.VerifyPassword("AlRowad@2026", hash, out bool needsRehash), "Verify should succeed");
            AssertFalse(needsRehash, "Current hash should not require rehash");
        }

        private static void TestPasswordSingleChar()
        {
            string hash = PasswordHasher.HashPassword("1");
            AssertTrue(PasswordHasher.VerifyPassword("1", hash, out bool needsRehash), "Single-char password must verify");
            AssertFalse(needsRehash, "Should not require rehash");
            AssertFalse(PasswordHasher.VerifyPassword("2", hash, out _), "Different single-char must fail");
        }

        private static void TestPasswordWrongRejected()
        {
            string hash = PasswordHasher.HashPassword("secret");
            AssertFalse(PasswordHasher.VerifyPassword("wrong", hash, out bool needsRehash), "Wrong password must fail");
            AssertFalse(needsRehash, "Failed verify must not trigger rehash");
        }

        private static void TestPasswordDistinctSalts()
        {
            string h1 = PasswordHasher.HashPassword("same");
            string h2 = PasswordHasher.HashPassword("same");
            AssertTrue(!string.Equals(h1, h2, StringComparison.Ordinal), "Distinct salts must produce different hashes");
        }

        private static void TestPasswordLegacyUpgrade()
        {
            AssertTrue(PasswordHasher.VerifyPassword("1", "1", out bool needsRehash), "Legacy plaintext match should succeed");
            AssertTrue(needsRehash, "Legacy plaintext match must set needsRehash=true");
            AssertFalse(PasswordHasher.VerifyPassword("2", "1", out bool wrongRehash), "Legacy mismatch must fail");
            AssertFalse(wrongRehash, "Legacy mismatch must not trigger rehash");
        }

        private static void TestPasswordLowIterationRehash()
        {
            string oldHash = PasswordHasher.HashPassword("abc", 10000);
            AssertTrue(PasswordHasher.VerifyPassword("abc", oldHash, out bool needsRehash), "Lower-iteration hash should verify");
            AssertTrue(needsRehash, "Lower-iteration hash must set needsRehash=true");
        }

        private static void TestPasswordMalformedRejected()
        {
            AssertFalse(PasswordHasher.VerifyPassword("x", "PBKDF2$notanumber$bad$bad", out _), "Malformed PBKDF2 must fail");
            AssertFalse(PasswordHasher.VerifyPassword("", "something", out _), "Empty password must fail");
            AssertFalse(PasswordHasher.VerifyPassword("x", "", out _), "Empty stored hash must fail");
        }

        #endregion

        #region CurrencyTafqeetHelper Tests

        private static void TestTafqeetZero()
        {
            AssertEqual("صفر ريال", CurrencyTafqeetHelper.ConvertToWords(0m), "Zero amount");
        }

        private static void TestTafqeetWholeNumber()
        {
            AssertEqual("فقط مائة وخمسون ريال لا غير", CurrencyTafqeetHelper.ConvertToWords(150m), "150 riyals");
        }

        private static void TestTafqeetRoundingOverflow()
        {
            // Bug regression: previously produced "فقط عشرة ريال ومائة فلس لا غير"
            AssertEqual("فقط أحد عشر ريال لا غير", CurrencyTafqeetHelper.ConvertToWords(10.996m), "10.996 rounds to 11");
        }

        private static void TestTafqeetTinyRoundsToZero()
        {
            AssertEqual("صفر ريال", CurrencyTafqeetHelper.ConvertToWords(0.001m), "0.001 rounds to zero");
        }

        private static void TestTafqeetNegative()
        {
            AssertEqual("فقط خمسة ريال وخمسون فلس لا غير", CurrencyTafqeetHelper.ConvertToWords(-5.50m), "Negative amount");
        }

        private static void TestTafqeetLargeNumbers()
        {
            string actual = CurrencyTafqeetHelper.ConvertToWords(1002000m);
            AssertEqual("فقط مليون وألفان ريال لا غير", actual, "1,002,000 riyals");
        }

        #endregion

        #region MarketerLinePricingEngine Tests

        private static void TestPricingNetQuantityClamp()
        {
            decimal net = MarketerLinePricingEngine.CalculateNetQuantity(10m, 15m, out decimal clamped);
            AssertEqual(10m, clamped, "Discount clamped to rawQty");
            AssertEqual(0m, net, "Net quantity is 0");

            decimal net2 = MarketerLinePricingEngine.CalculateNetQuantity(10m, -2m, out decimal clamped2);
            AssertEqual(0m, clamped2, "Negative discount clamped to 0");
            AssertEqual(10m, net2, "Net quantity stays 10");
        }

        private static void TestPricingFromUnitPrice()
        {
            var defaults = new AgencyDeductionDefaultsDto
            {
                AgencyDiscountType = "PERCENT",
                AgencyDiscountValue = 5m,
                ZakatType = "PERCENT",
                ZakatValue = 2.5m
            };

            var r = MarketerLinePricingEngine.CalculateFromUnitPrice(10m, 2m, 100m, defaults);
            AssertEqual(8m, r.NetQuantity, "NetQuantity");
            AssertEqual(800m, r.GrossTotal, "GrossTotal");
            AssertEqual(40m, r.AgencyDiscount, "Agency 5%");
            AssertEqual(20m, r.ZakatAmount, "Zakat 2.5%");
            AssertEqual(740m, r.NetAmount, "NetAmount");
        }

        private static void TestPricingFromGrossTotal()
        {
            var r = MarketerLinePricingEngine.CalculateFromGrossTotal(3m, 0m, 10000m, null);
            AssertEqual(10000m, r.GrossTotal, "Exact gross preserved");
            AssertEqual(3333.3333m, r.UnitPrice, "4-decimal unit price");
            AssertTrue(r.IsLaffaFractional, "10000/3 is fractional");
        }

        private static void TestPricingFromGrossTotalZeroQty()
        {
            var r = MarketerLinePricingEngine.CalculateFromGrossTotal(5m, 5m, 1000m, null);
            AssertEqual(0m, r.NetQuantity, "Zero netQty");
            AssertEqual(0m, r.GrossTotal, "Zero gross");
            AssertEqual(0m, r.UnitPrice, "Zero unit price");
        }

        private static void TestPricingFromNetAmountReverse()
        {
            var defaults = new AgencyDeductionDefaultsDto
            {
                AgencyDiscountType = "PERCENT",
                AgencyDiscountValue = 5m,
                ZakatType = "PERCENT",
                ZakatValue = 5m
            };

            var r = MarketerLinePricingEngine.CalculateFromNetAmount(10m, 0m, 900m, 0m, 0m, true, defaults);
            AssertEqual(900m, r.NetAmount, "Exact net preserved");
            AssertEqual(1000m, r.GrossTotal, "Reversed gross = 1000");
            AssertEqual(50m, r.AgencyDiscount, "Reversed agency = 50");
            AssertEqual(50m, r.ZakatAmount, "Reversed zakat = 50");
            AssertEqual(r.NetAmount, r.GrossTotal - r.AgencyDiscount - r.ZakatAmount, "Accounting identity holds");
        }

        private static void TestPricingManualDeductionsFloor()
        {
            var r = MarketerLinePricingEngine.RecalculateNetWithManualDeductions(1m, 0m, 100m, 100m, 80m, 50m);
            AssertEqual(0m, r.NetAmount, "Net floored at 0");
        }

        private static void TestPricingIsFractional()
        {
            AssertFalse(MarketerLinePricingEngine.IsFractionalLaffaPrice(11000m, 4m), "11000/4=2750 exact");
            AssertTrue(MarketerLinePricingEngine.IsFractionalLaffaPrice(10000m, 3m), "10000/3 repeating");
        }

        #endregion

        #region SystemSettingsHelper & ScreenPermissionAttribute Tests

        private static void TestSettingsClamp()
        {
            AssertEqual(0, SystemSettingsHelper.ClampDecimals(-5), "Negative clamps to 0");
            AssertEqual(0, SystemSettingsHelper.ClampDecimals(0), "0 stays 0");
            AssertEqual(3, SystemSettingsHelper.ClampDecimals(3), "3 stays 3");
            AssertEqual(6, SystemSettingsHelper.ClampDecimals(12), "Above 6 clamps to 6");
        }

        private static void TestSettingsFormatStrings()
        {
            SystemSettingsHelper.ResetDefaults();
            AssertEqual("#,##0", SystemSettingsHelper.GetFormatString(0), "0 decimals format");
            AssertEqual("#,##0.00", SystemSettingsHelper.GetFormatString(2), "2 decimals format");
            AssertEqual("#,##0.0000", SystemSettingsHelper.GetFormatString(4), "4 decimals format");
            AssertEqual("N2", SystemSettingsHelper.GetGridFormat(NumericCategory.AccountingAmount), "Accounting grid format");
            AssertEqual("N4", SystemSettingsHelper.GetGridFormat(NumericCategory.ExchangeRate), "Exchange rate grid format");
        }

        private static void TestSettingsApply()
        {
            SystemSettingsHelper.ResetDefaults();
            SystemSettingsHelper.ApplySettings(new Dictionary<string, string>
            {
                [SystemSettingKeys.AccountingDecimals] = "3",
                [SystemSettingKeys.ExchangeRateDecimals] = "5",
                [SystemSettingKeys.SalesPriceDecimals] = "0",
                [SystemSettingKeys.SalesQuantityDecimals] = "4",
                [SystemSettingKeys.SalesDiscountDecimals] = "1",
                [SystemSettingKeys.InventoryPriceDecimals] = "9", // clamps to 6
                [SystemSettingKeys.InventoryQuantityDecimals] = "-2" // clamps to 0
            });

            AssertEqual(3, SystemSettingsHelper.GetDecimals(NumericCategory.AccountingAmount), "Accounting=3");
            AssertEqual(5, SystemSettingsHelper.GetDecimals(NumericCategory.ExchangeRate), "ExchangeRate=5");
            AssertEqual(0, SystemSettingsHelper.GetDecimals(NumericCategory.SalesPrice), "SalesPrice=0");
            AssertEqual(4, SystemSettingsHelper.GetDecimals(NumericCategory.SalesQuantity), "SalesQty=4");
            AssertEqual(1, SystemSettingsHelper.GetDecimals(NumericCategory.DiscountPercent), "Discount=1");
            AssertEqual(6, SystemSettingsHelper.GetDecimals(NumericCategory.InventoryPrice), "InvPrice clamped to 6");
            AssertEqual(0, SystemSettingsHelper.GetDecimals(NumericCategory.InventoryQuantity), "InvQty clamped to 0");
            SystemSettingsHelper.ResetDefaults();
        }

        private static void TestSettingsApplyInvalidIgnored()
        {
            SystemSettingsHelper.ResetDefaults();
            SystemSettingsHelper.ApplySettings(new Dictionary<string, string>
            {
                [SystemSettingKeys.AccountingDecimals] = "abc",
                [SystemSettingKeys.SalesPriceDecimals] = ""
            });
            AssertEqual(2, SystemSettingsHelper.AccountingDecimals, "Invalid text keeps fallback");
            AssertEqual(2, SystemSettingsHelper.SalesPriceDecimals, "Empty text keeps fallback");
        }

        private static void TestSettingsRoundAndFormat()
        {
            SystemSettingsHelper.ResetDefaults();
            SystemSettingsHelper.AccountingDecimals = 3;
            AssertEqual(123.457m, SystemSettingsHelper.Round(123.4565m, NumericCategory.AccountingAmount), "AwayFromZero round to 3");
            AssertEqual("1,250.000", SystemSettingsHelper.Format(1250m, NumericCategory.AccountingAmount), "Format 3 decimals");

            SystemSettingsHelper.AccountingDecimals = 0;
            AssertEqual("1,251", SystemSettingsHelper.Format(1250.6m, NumericCategory.AccountingAmount), "Format 0 decimals");
            SystemSettingsHelper.ResetDefaults();
        }

        private static void TestScreenPermissionAttribute()
        {
            var attr = new ScreenPermissionAttribute("إدارة النظام", "بيانات المستخدمين")
            {
                SortOrder = 60,
                CustomCode = "Frm_Users"
            };
            AssertEqual("إدارة النظام", attr.ModuleName, "ModuleName");
            AssertEqual("بيانات المستخدمين", attr.DisplayName, "DisplayName");
            AssertEqual(60, attr.SortOrder, "SortOrder");
            AssertEqual("Frm_Users", attr.CustomCode, "CustomCode");
        }

        #endregion

        #region UserSession Permission Engine Tests

        private static void TestSessionSuperAdminBypass()
        {
            UserSession.SetSession(new UserEntity { UserID = 1, Username = "admin", FullName = "Admin", IsActive = true, IsSuperAdmin = true });
            UserSession.SetPermissions(null);
            AssertTrue(UserSession.HasPermission("AnyScreen"), "SuperAdmin can view any screen");
            AssertTrue(UserSession.HasPermission("AnyScreen", PermissionAction.Delete), "SuperAdmin can delete on any screen");
            UserSession.ClearSession();
        }

        private static void TestSessionStandardUserActions()
        {
            UserSession.SetSession(new UserEntity { UserID = 5, Username = "cashier", FullName = "Cashier", IsActive = true, IsSuperAdmin = false });
            UserSession.SetPermissions(new[]
            {
                new UserPermissionGrant
                {
                    PermissionCode = "ReceiptVoucher",
                    CanView = true,
                    CanAdd = true,
                    CanEdit = false,
                    CanDelete = false,
                    CanPrint = true
                }
            });

            AssertTrue(UserSession.HasPermission("ReceiptVoucher", PermissionAction.View), "View allowed");
            AssertTrue(UserSession.HasPermission("ReceiptVoucher", PermissionAction.Add), "Add allowed");
            AssertFalse(UserSession.HasPermission("ReceiptVoucher", PermissionAction.Edit), "Edit denied");
            AssertFalse(UserSession.HasPermission("ReceiptVoucher", PermissionAction.Delete), "Delete denied");
            AssertTrue(UserSession.HasPermission("ReceiptVoucher", PermissionAction.Print), "Print allowed");
            AssertFalse(UserSession.HasPermission("Frm_Users", PermissionAction.View), "Unlisted screen denied");
            UserSession.ClearSession();
        }

        private static void TestSessionCaseInsensitive()
        {
            UserSession.SetSession(new UserEntity { UserID = 6, Username = "u", FullName = "U", IsActive = true, IsSuperAdmin = false });
            UserSession.SetPermissions(new[]
            {
                new UserPermissionGrant { PermissionCode = "Paymentvoucher", CanView = true }
            });
            AssertTrue(UserSession.HasPermission("PaymentVoucher", PermissionAction.View), "Case-insensitive lookup");
            UserSession.ClearSession();
        }

        private static void TestSessionSwitchClearsOld()
        {
            UserSession.SetSession(new UserEntity { UserID = 10, Username = "a", FullName = "A", IsActive = true, IsSuperAdmin = false });
            UserSession.SetPermissions(new[]
            {
                new UserPermissionGrant { PermissionCode = "AccountsForm", CanView = true }
            });
            AssertTrue(UserSession.HasPermission("AccountsForm"), "User 10 has access");

            UserSession.SetSession(new UserEntity { UserID = 11, Username = "b", FullName = "B", IsActive = true, IsSuperAdmin = false });
            AssertFalse(UserSession.HasPermission("AccountsForm"), "Switching user clears old permissions");
            UserSession.ClearSession();
        }

        private static void TestSessionClearRevokesAll()
        {
            UserSession.SetSession(new UserEntity { UserID = 1, Username = "admin", FullName = "Admin", IsActive = true, IsSuperAdmin = true });
            UserSession.ClearSession();
            AssertFalse(UserSession.HasPermission("AccountsForm"), "Cleared session has no permissions");
        }

        #endregion

        #region ErrorCatalog Tests

        private static void TestErrorCatalogSqlNumbers()
        {
            AssertEqual("ERR-SQL-001", ErrorCatalog.ResolveSqlErrorNumber(2627).ErrorCode, "Unique key violation 2627");
            AssertEqual("ERR-SQL-001", ErrorCatalog.ResolveSqlErrorNumber(2601).ErrorCode, "Duplicate index 2601");
            AssertEqual("ERR-SQL-002", ErrorCatalog.ResolveSqlErrorNumber(547).ErrorCode, "FK violation 547");
            AssertEqual("ERR-SQL-003", ErrorCatalog.ResolveSqlErrorNumber(8152).ErrorCode, "String truncation 8152");
            AssertEqual("ERR-SQL-003", ErrorCatalog.ResolveSqlErrorNumber(2628).ErrorCode, "String truncation 2628");
            AssertEqual("ERR-SQL-004", ErrorCatalog.ResolveSqlErrorNumber(53).ErrorCode, "Server unreachable 53");
            AssertEqual("ERR-SQL-005", ErrorCatalog.ResolveSqlErrorNumber(18456).ErrorCode, "Login failed 18456");
            AssertEqual("ERR-SQL-006", ErrorCatalog.ResolveSqlErrorNumber(1205).ErrorCode, "Deadlock 1205");
            AssertEqual("ERR-SQL-007", ErrorCatalog.ResolveSqlErrorNumber(-2).ErrorCode, "Timeout -2");
        }

        private static void TestErrorCatalogUnknownSqlNumber()
        {
            var info = ErrorCatalog.ResolveSqlErrorNumber(9999);
            AssertEqual("ERR-SQL-9999", info.ErrorCode, "Unknown SQL error fallback");
        }

        private static void TestErrorCatalogUiAndImage()
        {
            var gridErr = ErrorCatalog.Resolve(new ArgumentException("Parameter is not valid."), "DataGridView.DataError");
            AssertEqual("ERR-UI-001", gridErr.ErrorCode, "DataGridView.DataError maps to ERR-UI-001");

            var imgErr = ErrorCatalog.Resolve(new ArgumentException("Invalid Image data"));
            AssertEqual("ERR-UI-001", imgErr.ErrorCode, "Image ArgumentException maps to ERR-UI-001");

            var argErr = ErrorCatalog.Resolve(new ArgumentException("Bad parameter"));
            AssertEqual("ERR-APP-001", argErr.ErrorCode, "General ArgumentException maps to ERR-APP-001");
        }

        private static void TestErrorCatalogExceptions()
        {
            AssertEqual("ERR-IO-001", ErrorCatalog.Resolve(new DirectoryNotFoundException("missing")).ErrorCode, "DirectoryNotFoundException");
            AssertEqual("ERR-IO-002", ErrorCatalog.Resolve(new UnauthorizedAccessException("denied")).ErrorCode, "UnauthorizedAccessException");
            AssertEqual("ERR-IO-003", ErrorCatalog.Resolve(new IOException("locked")).ErrorCode, "IOException");
            AssertEqual("ERR-APP-002", ErrorCatalog.Resolve(new FormatException("bad format")).ErrorCode, "FormatException");
            AssertEqual("ERR-APP-002", ErrorCatalog.Resolve(new OverflowException("overflow")).ErrorCode, "OverflowException");
            AssertEqual("ERR-GEN-999", ErrorCatalog.Resolve(null).ErrorCode, "Null exception fallback");
            AssertEqual("ERR-IO-001", ErrorCatalog.Resolve(new Exception("wrap", new FileNotFoundException())).ErrorCode, "Unwraps inner exception");
        }

        private static void TestErrorCatalogFormatMessage()
        {
            var info = ErrorCatalog.ResolveSqlErrorNumber(547);
            string formatted = ErrorCatalog.FormatUserMessage(info);
            AssertTrue(formatted.Contains("رقم الخطأ: ERR-SQL-002"), "Formatted message must contain error code");
            AssertTrue(ErrorCatalog.FormatUserMessage(null).Contains("ERR-GEN-999"), "Null info formats safely with ERR-GEN-999");
        }

        #endregion

        #region QuickScreenNavigationService Tests

        private static void TestQuickNavLoggedOutReturnsEmpty()
        {
            UserSession.ClearSession();
            var list = QuickScreenNavigationService.DiscoverAllowedOperationalScreens(typeof(Program).Assembly);
            AssertEqual(0, list.Count, "Logged-out session must return 0 screens");
        }

        private static void TestQuickNavPermissionAndBlockedFilter()
        {
            var candidates = new List<QuickScreenItemDto>
            {
                new QuickScreenItemDto { PermissionCode = "ReceiptVoucher", ModuleName = "الحسابات", DisplayName = "سند قبض", SortOrder = 2 },
                new QuickScreenItemDto { PermissionCode = "Frm_Users", ModuleName = "إدارة النظام", DisplayName = "بيانات المستخدمين", SortOrder = 1 },
                new QuickScreenItemDto { PermissionCode = "DevelopmentLauncherForm", ModuleName = "التطوير", DisplayName = "Dev", SortOrder = 0 },
                new QuickScreenItemDto { PermissionCode = "Frm_QuickScreenNavigator", ModuleName = "النظام", DisplayName = "Nav", SortOrder = 0 },
                new QuickScreenItemDto { PermissionCode = "LongUesr", ModuleName = "النظام", DisplayName = "Login", SortOrder = 0 },
                new QuickScreenItemDto { PermissionCode = "ReceiptVoucher", ModuleName = "الحسابات", DisplayName = "سند قبض مكرر", SortOrder = 3 },
            };

            var allowed = QuickScreenNavigationService.FilterByPermission(
                candidates,
                code => !string.Equals(code, "Frm_Users", StringComparison.OrdinalIgnoreCase));

            AssertEqual(1, allowed.Count, "Only authorized, non-blocked, deduplicated screen should remain");
            AssertEqual("ReceiptVoucher", allowed[0].PermissionCode, "Expected ReceiptVoucher");
        }

        private static void TestQuickNavModuleOptions()
        {
            var screens = new List<QuickScreenItemDto>
            {
                new QuickScreenItemDto { PermissionCode = "A", ModuleName = "المبيعات", DisplayName = "فواتير" },
                new QuickScreenItemDto { PermissionCode = "B", ModuleName = "الحسابات", DisplayName = "سندات" },
                new QuickScreenItemDto { PermissionCode = "C", ModuleName = "المبيعات", DisplayName = "عملاء" },
            };

            var modules = QuickScreenNavigationService.GetModuleOptions(screens);
            AssertEqual(3, modules.Count, "Should contain All + 2 distinct modules");
            AssertEqual(QuickScreenNavigationService.AllModulesOption, modules[0], "First option must be AllModulesOption");
        }

        private static void TestQuickNavSearchAndModuleFilter()
        {
            var screens = new List<QuickScreenItemDto>
            {
                new QuickScreenItemDto { PermissionCode = "ReceiptVoucher", ModuleName = "إدارة الحسابات", DisplayName = "سند قبض" },
                new QuickScreenItemDto { PermissionCode = "PaymentVoucher", ModuleName = "إدارة الحسابات", DisplayName = "سند صرف" },
                new QuickScreenItemDto { PermissionCode = "Customers", ModuleName = "إدارة المبيعات", DisplayName = "العملاء" },
            };

            var byModule = QuickScreenNavigationService.FilterScreens(screens, "إدارة الحسابات", "");
            AssertEqual(2, byModule.Count, "Module filter should return 2 accounting screens");

            var byArabicSearch = QuickScreenNavigationService.FilterScreens(screens, QuickScreenNavigationService.AllModulesOption, "قبض");
            AssertEqual(1, byArabicSearch.Count, "Arabic search should return ReceiptVoucher");
            AssertEqual("ReceiptVoucher", byArabicSearch[0].PermissionCode, "Expected ReceiptVoucher");

            var byCodeSearch = QuickScreenNavigationService.FilterScreens(screens, "إدارة المبيعات", "cust");
            AssertEqual(1, byCodeSearch.Count, "Case-insensitive code search should return Customers");
        }

        #endregion

        #region VendorRestoreGuard Tests

        private static void TestVendorHashValidation()
        {
            string validHash = PasswordHasher.HashPassword("Vendor#2026!");
            AssertTrue(VendorRestoreGuard.IsValidPbkdf2Hash(validHash), "Valid PBKDF2 hash must pass");
            AssertFalse(VendorRestoreGuard.IsValidPbkdf2Hash(""), "Empty string must fail");
            AssertFalse(VendorRestoreGuard.IsValidPbkdf2Hash("plaintext123"), "Plaintext must fail");
            AssertFalse(VendorRestoreGuard.IsValidPbkdf2Hash("PBKDF2$100$AAAA$BBBB"), "Too few iterations must fail");
            AssertFalse(VendorRestoreGuard.IsValidPbkdf2Hash("PBKDF2$100000$notbase64$bad"), "Invalid base64 must fail");
            AssertFalse(VendorRestoreGuard.IsValidPbkdf2Hash("PBKDF2$100000$AAAA"), "Wrong segment count must fail");
        }

        private static void TestVendorUnconfiguredFailsClosed()
        {
            bool ok = VendorRestoreGuard.ValidateConfirmation(
                "AlRowad_ERP_Dev", "AlRowad_ERP_Dev", "anything", "", 0, null, DateTime.UtcNow,
                out bool pwFailed, out string msg);
            AssertFalse(ok, "Unconfigured hash must fail closed");
            AssertFalse(pwFailed, "Should not count as password failure when unconfigured");
            AssertTrue(msg.Contains("VendorRestorePasswordHash"), "Error should mention config key");
        }

        private static void TestVendorLockoutBlocks()
        {
            string validHash = PasswordHasher.HashPassword("Vendor#2026!");
            DateTime now = DateTime.UtcNow;
            DateTime lockoutUntil = now.AddSeconds(45);

            bool ok = VendorRestoreGuard.ValidateConfirmation(
                "AlRowad_ERP_Dev", "AlRowad_ERP_Dev", "Vendor#2026!", validHash, 0, lockoutUntil, now,
                out bool pwFailed, out string msg);
            AssertFalse(ok, "Active lockout must block even correct password");
            AssertFalse(pwFailed, "Lockout rejection should not increment failure counter");
            AssertTrue(msg.Contains("45"), "Message should include remaining seconds");
        }

        private static void TestVendorWrongDbName()
        {
            string validHash = PasswordHasher.HashPassword("Vendor#2026!");
            bool ok = VendorRestoreGuard.ValidateConfirmation(
                "WrongDb", "AlRowad_ERP_Dev", "Vendor#2026!", validHash, 0, null, DateTime.UtcNow,
                out bool pwFailed, out string msg);
            AssertFalse(ok, "Mismatched DB name must be rejected");
            AssertFalse(pwFailed, "DB name mismatch should not count as password failure");
            AssertTrue(msg.Contains("AlRowad_ERP_Dev"), "Message should show expected DB name");
        }

        private static void TestVendorWrongPasswordAndLockoutMessage()
        {
            string validHash = PasswordHasher.HashPassword("Vendor#2026!");
            DateTime now = DateTime.UtcNow;

            bool emptyOk = VendorRestoreGuard.ValidateConfirmation(
                "AlRowad_ERP_Dev", "AlRowad_ERP_Dev", "", validHash, 0, null, now,
                out bool emptyPwFailed, out _);
            AssertFalse(emptyOk, "Empty password must fail");
            AssertFalse(emptyPwFailed, "Empty password should not increment lockout counter");

            bool attempt1 = VendorRestoreGuard.ValidateConfirmation(
                "AlRowad_ERP_Dev", "AlRowad_ERP_Dev", "wrong1", validHash, 0, null, now,
                out bool failed1, out string msg1);
            AssertFalse(attempt1, "Wrong password #1 must fail");
            AssertTrue(failed1, "Wrong password must set passwordFailed=true");
            AssertTrue(msg1.Contains("2"), "Should show 2 remaining attempts");

            bool attempt3 = VendorRestoreGuard.ValidateConfirmation(
                "AlRowad_ERP_Dev", "AlRowad_ERP_Dev", "wrong3", validHash, 2, null, now,
                out bool failed3, out string msg3);
            AssertFalse(attempt3, "Wrong password #3 must fail");
            AssertTrue(failed3, "Wrong password #3 must set passwordFailed=true");
            AssertTrue(msg3.Contains("قفل"), "Should announce temporary lockout on 3rd failure");
        }

        private static void TestVendorValidConfirmation()
        {
            string validHash = PasswordHasher.HashPassword("Vendor#2026!");
            bool ok = VendorRestoreGuard.ValidateConfirmation(
                "  alrowad_erp_dev  ", "AlRowad_ERP_Dev", "Vendor#2026!", validHash, 1, null, DateTime.UtcNow,
                out bool pwFailed, out string msg);
            AssertTrue(ok, "Exact DB name (case-insensitive, trimmed) + valid password must succeed");
            AssertFalse(pwFailed, "passwordFailed must be false on success");
            AssertEqual(string.Empty, msg, "Error message must be empty on success");
        }

        private static void TestVendorLoginValidation()
        {
            string validHash = PasswordHasher.HashPassword("Maint#2026!");
            DateTime now = DateTime.UtcNow;

            AssertFalse(VendorRestoreGuard.ValidateVendorLogin("Maint#2026!", "", 0, null, now, out bool uncfgFail, out _), "Unconfigured login must fail closed");
            AssertFalse(uncfgFail, "Unconfigured must not increment failed attempts");

            AssertFalse(VendorRestoreGuard.ValidateVendorLogin("Maint#2026!", validHash, 0, now.AddSeconds(30), now, out bool lockFail, out string lockMsg), "Lockout must block login");
            AssertFalse(lockFail, "Lockout must not increment failed attempts");
            AssertTrue(lockMsg.Contains("30"), "Lockout message must show remaining seconds");

            AssertFalse(VendorRestoreGuard.ValidateVendorLogin("wrong", validHash, 2, null, now, out bool badFail, out string badMsg), "Wrong login password must fail");
            AssertTrue(badFail, "Wrong login password must flag passwordFailed");
            AssertTrue(badMsg.Contains("قفل"), "3rd wrong login password must announce lockout");

            AssertTrue(VendorRestoreGuard.ValidateVendorLogin("Maint#2026!", validHash, 0, null, now, out bool okFail, out string okMsg), "Valid login password must succeed");
            AssertFalse(okFail, "Valid login must not flag passwordFailed");
            AssertEqual(string.Empty, okMsg, "Valid login must have empty error message");
        }

        private static void TestVendorSessionLockout()
        {
            DateTime now = DateTime.UtcNow;
            VendorRestoreGuard.ResetSessionLockout();
            AssertEqual(0, VendorRestoreGuard.SessionFailedAttempts, "Initial failures = 0");
            AssertTrue(VendorRestoreGuard.SessionLockoutUntilUtc == null, "Initial lockout = null");

            VendorRestoreGuard.RegisterSessionFailure(now);
            VendorRestoreGuard.RegisterSessionFailure(now);
            AssertEqual(2, VendorRestoreGuard.SessionFailedAttempts, "Two failures tracked");
            AssertTrue(VendorRestoreGuard.SessionLockoutUntilUtc == null, "Not locked before 3rd failure");

            VendorRestoreGuard.RegisterSessionFailure(now);
            AssertEqual(0, VendorRestoreGuard.SessionFailedAttempts, "Counter resets after triggering lockout");
            AssertTrue(VendorRestoreGuard.SessionLockoutUntilUtc.HasValue && VendorRestoreGuard.SessionLockoutUntilUtc.Value > now, "Lockout deadline must be in future");

            VendorRestoreGuard.ResetSessionLockout();
            AssertEqual(0, VendorRestoreGuard.SessionFailedAttempts, "Reset clears failures");
            AssertTrue(VendorRestoreGuard.SessionLockoutUntilUtc == null, "Reset clears lockout");
        }

        private static void TestQuickNavBlocksVendorForms()
        {
            var candidates = new List<QuickScreenItemDto>
            {
                new QuickScreenItemDto { PermissionCode = "Frm_VendorMaintenanceLogin", ModuleName = "إدارة النظام", DisplayName = "دخول الصيانة" },
                new QuickScreenItemDto { PermissionCode = "Frm_VendorMaintenanceConsole", ModuleName = "إدارة النظام", DisplayName = "وحدة الصيانة" },
                new QuickScreenItemDto { PermissionCode = "Frm_VendorRestoreConfirm", ModuleName = "إدارة النظام", DisplayName = "تأكيد الاستعادة" },
                new QuickScreenItemDto { PermissionCode = "FrmBackupSettings", ModuleName = "إدارة النظام", DisplayName = "النسخ الاحتياطي" },
            };

            var allowed = QuickScreenNavigationService.FilterByPermission(candidates, _ => true);
            AssertEqual(1, allowed.Count, "Only normal backup screen may appear even with full permissions");
            AssertEqual("FrmBackupSettings", allowed[0].PermissionCode, "Expected only FrmBackupSettings");
        }

        #endregion

        #region Minimal Assert Helpers

        private static void AssertTrue(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException("Assertion failed: " + message);
        }

        private static void AssertFalse(bool condition, string message)
        {
            if (condition) throw new InvalidOperationException("Assertion failed (expected false): " + message);
        }

        private static void AssertEqual<T>(T expected, T actual, string message)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                throw new InvalidOperationException($"{message} | expected: '{expected}', actual: '{actual}'");
        }

        #endregion
    }
}
