using AlRowad_ERP.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AlRowad_ERP.Services
{
    /// <summary>
    /// محرك تسعير وتوليد قيود محاسبية متوازنة لمسار الوكيل الوسيط (الحراجات).
    /// قواعد الاحتساب:
    ///   • وكالة الرعوي + الخصم الإضافي (Handling_Fee) يُخصمان من صافي المزارع.
    ///   • وكالة المشتري + المصاريف الإضافية تُضاف على إجمالي فاتورة المشتري.
    /// يدعم الوضعين:
    ///   1) AGGREGATED: قيد واحد متوازن عند تجميع الحراجات (مدين: المشتري / دائن: المزارعون + حسابات العمولات).
    ///   2) SEPARATE: قيد تسوية المزارع عند رأس الحراج + قيد المشتري عند التجميع عبر حساب وسيط الحراجات.
    /// </summary>
    public static class AuctionPricingEngine
    {
        public static decimal CalculateConfiguredAmount(decimal baseGross, decimal configuredValue, string valueType)
        {
            if (baseGross <= 0m || configuredValue <= 0m)
                return 0m;

            bool isPercent = string.Equals(valueType?.Trim(), "PERCENT", StringComparison.OrdinalIgnoreCase);
            decimal amount = isPercent ? baseGross * (configuredValue / 100m) : configuredValue;
            return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        }

        public static AuctionLinePricingResult CalculateSaleLine(
            decimal quantity,
            decimal unitPrice,
            AuctionPolicyDefaultsDto defaults,
            bool overrideAmounts = false,
            decimal manualCommission = 0m,
            decimal manualHandlingFee = 0m,
            decimal manualZakat = 0m)
        {
            decimal cleanQty = quantity < 0m ? 0m : Math.Round(quantity, 4, MidpointRounding.AwayFromZero);
            decimal cleanPrice = unitPrice < 0m ? 0m : Math.Round(unitPrice, 4, MidpointRounding.AwayFromZero);
            decimal gross = Math.Round(cleanQty * cleanPrice, 2, MidpointRounding.AwayFromZero);

            decimal commissionRate = 0m;
            decimal commissionAmount;
            decimal handlingFee;
            decimal zakatAmount;

            if (overrideAmounts)
            {
                commissionAmount = manualCommission < 0m ? 0m : Math.Round(manualCommission, 2, MidpointRounding.AwayFromZero);
                handlingFee = manualHandlingFee < 0m ? 0m : Math.Round(manualHandlingFee, 2, MidpointRounding.AwayFromZero);
                zakatAmount = manualZakat < 0m ? 0m : Math.Round(manualZakat, 2, MidpointRounding.AwayFromZero);
                commissionRate = gross > 0m ? Math.Round((commissionAmount / gross) * 100m, 2, MidpointRounding.AwayFromZero) : 0m;
            }
            else if (defaults != null)
            {
                bool isPercent = string.Equals(defaults.FarmerCommissionType?.Trim(), "PERCENT", StringComparison.OrdinalIgnoreCase);
                commissionRate = isPercent ? Math.Round(Math.Max(0m, defaults.FarmerCommissionValue), 2, MidpointRounding.AwayFromZero) : 0m;
                commissionAmount = CalculateConfiguredAmount(gross, defaults.FarmerCommissionValue, defaults.FarmerCommissionType);
                zakatAmount = CalculateConfiguredAmount(gross, defaults.ZakatValue, defaults.ZakatType);
                handlingFee = 0m;
            }
            else
            {
                commissionAmount = 0m;
                zakatAmount = 0m;
                handlingFee = 0m;
            }

            if (commissionAmount + zakatAmount + handlingFee > gross && gross > 0m)
                throw new InvalidOperationException(
                    $"مجموع الاستقطاعات ({(commissionAmount + zakatAmount + handlingFee):N2}) يتجاوز إجمالي السطر ({gross:N2}).");

            decimal netToFarmer = Math.Round(gross - commissionAmount - zakatAmount - handlingFee, 2, MidpointRounding.AwayFromZero);
            if (netToFarmer < 0m) netToFarmer = 0m;

            return new AuctionLinePricingResult
            {
                GrossTotal = gross,
                CommissionRate = commissionRate,
                CommissionAmount = commissionAmount,
                HandlingFee = handlingFee,
                ZakatAmount = zakatAmount,
                NetToFarmer = netToFarmer
            };
        }

        public static AuctionBuyerTotalsResult CalculateBuyerTotals(
            decimal linesGrossTotal,
            decimal extraCharges,
            AuctionPolicyDefaultsDto defaults,
            bool overrideBuyerFee = false,
            decimal manualBuyerFee = 0m,
            decimal totalQuantity = 1m)
        {
            decimal cleanGross = linesGrossTotal < 0m ? 0m : Math.Round(linesGrossTotal, 2, MidpointRounding.AwayFromZero);
            decimal cleanExtra = extraCharges < 0m ? 0m : Math.Round(extraCharges, 2, MidpointRounding.AwayFromZero);

            decimal buyerFee;
            if (overrideBuyerFee)
            {
                buyerFee = manualBuyerFee < 0m ? 0m : Math.Round(manualBuyerFee, 2, MidpointRounding.AwayFromZero);
            }
            else if (defaults != null)
            {
                bool isPercent = string.Equals(defaults.BuyerFeeType?.Trim(), "PERCENT", StringComparison.OrdinalIgnoreCase);
                if (isPercent)
                {
                    buyerFee = CalculateConfiguredAmount(cleanGross, defaults.BuyerFeeValue, defaults.BuyerFeeType);
                }
                else
                {
                    decimal cleanQty = totalQuantity < 0m ? 0m : totalQuantity;
                    decimal cleanRate = defaults.BuyerFeeValue < 0m ? 0m : defaults.BuyerFeeValue;
                    buyerFee = (cleanGross > 0m && cleanQty > 0m && cleanRate > 0m)
                        ? Math.Round(cleanQty * cleanRate, 2, MidpointRounding.AwayFromZero)
                        : 0m;
                }
            }
            else
            {
                buyerFee = 0m;
            }

            decimal finalNet = Math.Round(cleanGross + buyerFee + cleanExtra, 2, MidpointRounding.AwayFromZero);
            return new AuctionBuyerTotalsResult
            {
                TotalAmount = cleanGross,
                BuyerFeeAmount = buyerFee,
                ExtraCharges = cleanExtra,
                FinalNetAmount = finalNet
            };
        }

        /// <summary>
        /// الوضع 1 (AGGREGATED): قيد واحد متوازن عند تجميع الحراجات:
        ///   مدين: حساب المشتري = TotalGross + BuyerFee + ExtraCharges
        ///   دائن: حسابات المزارعين (مجمّعاً لكل مزارع) + حساب وكالة الرعوي + حساب الخصم الإضافي + حساب وكالة المشتري
        /// </summary>
        public static List<AuctionJournalLineDto> BuildAggregatedBuyerJournalLines(
            string invoiceCode,
            string buyerAccId,
            decimal totalGross,
            decimal buyerFeeAmount,
            decimal extraCharges,
            IEnumerable<(string FarmerAccId, decimal NetToFarmer, decimal CommissionAmount, decimal HandlingFee)> farmerLines,
            string farmerCommissionAccId,
            string handlingFeeAccId,
            string buyerFeeAccId)
        {
            if (string.IsNullOrWhiteSpace(buyerAccId))
                throw new InvalidOperationException("يجب ربط حساب مالي نشط للمشتري.");

            var source = farmerLines?.ToList() ?? new List<(string, decimal, decimal, decimal)>();
            if (source.Count == 0)
                throw new InvalidOperationException("لا توجد سطور لبناء قيد فاتورة الحراج.");

            decimal grossR = Math.Round(totalGross, 2, MidpointRounding.AwayFromZero);
            decimal buyerFeeR = Math.Round(Math.Max(0m, buyerFeeAmount), 2, MidpointRounding.AwayFromZero);
            decimal extraR = Math.Round(Math.Max(0m, extraCharges), 2, MidpointRounding.AwayFromZero);
            decimal buyerDebit = Math.Round(grossR + buyerFeeR + extraR, 2, MidpointRounding.AwayFromZero);

            decimal totalFarmerComm = Math.Round(source.Sum(x => Math.Max(0m, x.CommissionAmount)), 2, MidpointRounding.AwayFromZero);
            decimal totalHandling = Math.Round(source.Sum(x => Math.Max(0m, x.HandlingFee)), 2, MidpointRounding.AwayFromZero);

            if (totalFarmerComm > 0m && string.IsNullOrWhiteSpace(farmerCommissionAccId))
                throw new InvalidOperationException("يوجد مبلغ وكالة رعوي ولم يتم ربط «حساب وكالة الرعوي (الحراجات)» في إعدادات نظام الوكلاء.");
            if (totalHandling > 0m && string.IsNullOrWhiteSpace(handlingFeeAccId))
                throw new InvalidOperationException("يوجد خصم إضافي/تحميل ولم يتم ربط «حساب الخصم الإضافي (الحراجات)» في إعدادات نظام الوكلاء.");
            if ((buyerFeeR + extraR) > 0m && string.IsNullOrWhiteSpace(buyerFeeAccId))
                throw new InvalidOperationException("توجد وكالة مشتري أو رسوم إضافية ولم يتم ربط «حساب وكالة المشتري (الحراجات)» في إعدادات نظام الوكلاء.");

            var journalLines = new List<AuctionJournalLineDto>
            {
                new AuctionJournalLineDto
                {
                    AccountId = buyerAccId.Trim(),
                    Debit = buyerDebit,
                    Credit = 0m,
                    Description = $"فاتورة تجميع حراجات رقم {invoiceCode} - مستحق على المشتري"
                }
            };

            foreach (var group in source.GroupBy(x => x.FarmerAccId?.Trim() ?? string.Empty, StringComparer.OrdinalIgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(group.Key))
                    throw new InvalidOperationException("أحد المزارعين غير مربوط بحساب مالي في دليل الحسابات.");

                decimal farmerNet = Math.Round(group.Sum(x => Math.Max(0m, x.NetToFarmer)), 2, MidpointRounding.AwayFromZero);
                if (farmerNet > 0m)
                {
                    journalLines.Add(new AuctionJournalLineDto
                    {
                        AccountId = group.Key,
                        Debit = 0m,
                        Credit = farmerNet,
                        Description = $"صافي مستحق للمزارع - فاتورة حراج رقم {invoiceCode}"
                    });
                }
            }

            if (totalFarmerComm > 0m)
            {
                journalLines.Add(new AuctionJournalLineDto
                {
                    AccountId = farmerCommissionAccId.Trim(),
                    Debit = 0m,
                    Credit = totalFarmerComm,
                    Description = $"وكالة الرعوي (الحراجات) - فاتورة رقم {invoiceCode}"
                });
            }

            if (totalHandling > 0m)
            {
                journalLines.Add(new AuctionJournalLineDto
                {
                    AccountId = handlingFeeAccId.Trim(),
                    Debit = 0m,
                    Credit = totalHandling,
                    Description = $"خصم إضافي/تحميل (الحراجات) - فاتورة رقم {invoiceCode}"
                });
            }

            decimal totalBuyerCharges = Math.Round(buyerFeeR + extraR, 2, MidpointRounding.AwayFromZero);
            if (totalBuyerCharges > 0m)
            {
                journalLines.Add(new AuctionJournalLineDto
                {
                    AccountId = buyerFeeAccId.Trim(),
                    Debit = 0m,
                    Credit = totalBuyerCharges,
                    Description = $"وكالة المشتري ورسوم إضافية (الحراجات) - فاتورة رقم {invoiceCode}"
                });
            }

            EnsureBalanced(journalLines);
            return journalLines;
        }

        /// <summary>
        /// الوضع 2أ (SEPARATE): قيد تسوية المزارع من رأس فاتورة الحراج الفوري:
        ///   مدين: حساب وسيط الحراجات = TotalGross
        ///   دائن: حساب المزارع = NetToFarmer + وكالة الرعوي + الخصم الإضافي
        /// </summary>
        public static List<AuctionJournalLineDto> BuildSeparateFarmerSettlementJournalLines(
            string receiptCode,
            string clearingAccId,
            string farmerAccId,
            decimal totalGross,
            decimal totalCommission,
            decimal totalHandling,
            string farmerCommissionAccId,
            string handlingFeeAccId,
            decimal totalZakat = 0m,
            string zakatAccId = null)
        {
            if (string.IsNullOrWhiteSpace(clearingAccId))
                throw new InvalidOperationException("الوضع المنفصل يتطلب ربط «حساب وسيط الحراجات (Auction_Clearing_Acc_ID)» في Agency_Settings.");
            if (string.IsNullOrWhiteSpace(farmerAccId))
                throw new InvalidOperationException("يجب ربط حساب مالي نشط للمزارع.");

            decimal grossR = Math.Round(totalGross, 2, MidpointRounding.AwayFromZero);
            decimal commR = Math.Round(Math.Max(0m, totalCommission), 2, MidpointRounding.AwayFromZero);
            decimal handlingR = Math.Round(Math.Max(0m, totalHandling), 2, MidpointRounding.AwayFromZero);
            decimal zakatR = Math.Round(Math.Max(0m, totalZakat), 2, MidpointRounding.AwayFromZero);
            decimal netFarmer = Math.Round(grossR - commR - handlingR - zakatR, 2, MidpointRounding.AwayFromZero);

            if (grossR <= 0m)
                throw new InvalidOperationException("إجمالي الحراج يجب أن يكون أكبر من الصفر.");
            if (netFarmer < 0m)
                throw new InvalidOperationException("إجمالي العمولات والزكاة والخصم الإضافي يتجاوز إجمالي الحراج.");
            if (commR > 0m && string.IsNullOrWhiteSpace(farmerCommissionAccId))
                throw new InvalidOperationException("يوجد مبلغ وكالة رعوي ولم يتم ربط «حساب وكالة الرعوي (الحراجات)».");
            if (handlingR > 0m && string.IsNullOrWhiteSpace(handlingFeeAccId))
                throw new InvalidOperationException("يوجد خصم إضافي/تحميل ولم يتم ربط «حساب الخصم الإضافي (الحراجات)».");
            if (zakatR > 0m && string.IsNullOrWhiteSpace(zakatAccId))
                throw new InvalidOperationException("يوجد مبلغ زكاة ولم يتم ربط «حساب الزكاة» في إعدادات نظام الوكلاء.");

            var lines = new List<AuctionJournalLineDto>
            {
                new AuctionJournalLineDto
                {
                    AccountId = clearingAccId.Trim(),
                    Debit = grossR,
                    Credit = 0m,
                    Description = $"تسوية حراج فوري رقم {receiptCode} - وسيط الحراجات"
                }
            };

            if (netFarmer > 0m)
            {
                lines.Add(new AuctionJournalLineDto
                {
                    AccountId = farmerAccId.Trim(),
                    Debit = 0m,
                    Credit = netFarmer,
                    Description = $"مستحق للمزارع عن حراج رقم {receiptCode}"
                });
            }

            if (commR > 0m)
            {
                lines.Add(new AuctionJournalLineDto
                {
                    AccountId = farmerCommissionAccId.Trim(),
                    Debit = 0m,
                    Credit = commR,
                    Description = $"وكالة الرعوي عن حراج رقم {receiptCode}"
                });
            }

            if (zakatR > 0m)
            {
                lines.Add(new AuctionJournalLineDto
                {
                    AccountId = zakatAccId.Trim(),
                    Debit = 0m,
                    Credit = zakatR,
                    Description = $"زكاة عن حراج رقم {receiptCode}"
                });
            }

            if (handlingR > 0m)
            {
                lines.Add(new AuctionJournalLineDto
                {
                    AccountId = handlingFeeAccId.Trim(),
                    Debit = 0m,
                    Credit = handlingR,
                    Description = $"خصم إضافي/تحميل عن حراج رقم {receiptCode}"
                });
            }

            EnsureBalanced(lines);
            return lines;
        }

        /// <summary>
        /// الوضع 2ب (SEPARATE): قيد فاتورة المشتري عند تجميع سطور مُسوَّاة مسبقاً للمزارع:
        ///   مدين: حساب المشتري = TotalGross + BuyerFee + ExtraCharges
        ///   دائن: حساب وسيط الحراجات = TotalGross + حساب وكالة المشتري = BuyerFee + ExtraCharges
        /// </summary>
        public static List<AuctionJournalLineDto> BuildSeparateBuyerJournalLines(
            string invoiceCode,
            string buyerAccId,
            string clearingAccId,
            decimal totalGross,
            decimal buyerFeeAmount,
            decimal extraCharges,
            string buyerFeeAccId)
        {
            if (string.IsNullOrWhiteSpace(buyerAccId))
                throw new InvalidOperationException("يجب ربط حساب مالي نشط للمشتري.");
            if (string.IsNullOrWhiteSpace(clearingAccId))
                throw new InvalidOperationException("الوضع المنفصل يتطلب ربط «حساب وسيط الحراجات (Auction_Clearing_Acc_ID)» في Agency_Settings.");

            decimal grossR = Math.Round(totalGross, 2, MidpointRounding.AwayFromZero);
            decimal buyerFeeR = Math.Round(Math.Max(0m, buyerFeeAmount), 2, MidpointRounding.AwayFromZero);
            decimal extraR = Math.Round(Math.Max(0m, extraCharges), 2, MidpointRounding.AwayFromZero);
            decimal buyerDebit = Math.Round(grossR + buyerFeeR + extraR, 2, MidpointRounding.AwayFromZero);
            decimal buyerCharges = Math.Round(buyerFeeR + extraR, 2, MidpointRounding.AwayFromZero);

            if (grossR <= 0m)
                throw new InvalidOperationException("إجمالي فاتورة المشتري يجب أن يكون أكبر من الصفر.");
            if (buyerCharges > 0m && string.IsNullOrWhiteSpace(buyerFeeAccId))
                throw new InvalidOperationException("توجد وكالة مشتري أو رسوم إضافية ولم يتم ربط «حساب وكالة المشتري (الحراجات)».");

            var lines = new List<AuctionJournalLineDto>
            {
                new AuctionJournalLineDto
                {
                    AccountId = buyerAccId.Trim(),
                    Debit = buyerDebit,
                    Credit = 0m,
                    Description = $"فاتورة تجميع حراجات رقم {invoiceCode} - مستحق على المشتري"
                },
                new AuctionJournalLineDto
                {
                    AccountId = clearingAccId.Trim(),
                    Debit = 0m,
                    Credit = grossR,
                    Description = $"إقفال وسيط الحراجات - فاتورة رقم {invoiceCode}"
                }
            };

            if (buyerCharges > 0m)
            {
                lines.Add(new AuctionJournalLineDto
                {
                    AccountId = buyerFeeAccId.Trim(),
                    Debit = 0m,
                    Credit = buyerCharges,
                    Description = $"وكالة المشتري ورسوم إضافية - فاتورة رقم {invoiceCode}"
                });
            }

            EnsureBalanced(lines);
            return lines;
        }

        private static void EnsureBalanced(List<AuctionJournalLineDto> lines)
        {
            decimal debit = Math.Round(lines.Sum(l => l.Debit), 2, MidpointRounding.AwayFromZero);
            decimal credit = Math.Round(lines.Sum(l => l.Credit), 2, MidpointRounding.AwayFromZero);
            if (debit != credit)
            {
                throw new InvalidOperationException(
                    $"خلل توازن القيد المحاسبي للحراجات: المدين ({debit:N2}) لا يساوي الدائن ({credit:N2}).");
            }
        }
    }
}
