using AlRowad_ERP.Models;
using System;

namespace AlRowad_ERP.Services
{
    public sealed class LinePricingResult
    {
        public decimal RawQuantity { get; set; }
        public decimal CountDiscount { get; set; }
        public decimal NetQuantity { get; set; }
        public decimal UnitPrice { get; set; }       // دقة 4 خانات (DECIMAL(18,4))
        public decimal GrossTotal { get; set; }      // الإجمالي الدقيق المحفوظ دون إعادة ضرب
        public decimal AgencyDiscount { get; set; }
        public decimal ZakatAmount { get; set; }
        public decimal NetAmount { get; set; }
        public bool IsLaffaFractional { get; set; }
    }

    public static class MarketerLinePricingEngine
    {
        public static decimal CalculateNetQuantity(decimal rawQty, decimal countDiscount, out decimal clampedDiscount)
        {
            if (rawQty < 0m) rawQty = 0m;
            clampedDiscount = countDiscount < 0m ? 0m : (countDiscount > rawQty ? rawQty : countDiscount);
            return Math.Round(rawQty - clampedDiscount, 2, MidpointRounding.AwayFromZero);
        }

        public static decimal CalculateConfiguredDeduction(decimal baseGross, decimal configuredValue, string deductionType)
        {
            if (baseGross <= 0m || configuredValue <= 0m) return 0m;

            bool isPercent = string.Equals(deductionType?.Trim(), "PERCENT", StringComparison.OrdinalIgnoreCase);
            decimal amount = isPercent ? baseGross * (configuredValue / 100m) : configuredValue;
            return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// 1. الحساب الاعتيادي عند إدخال سعر الوحدة
        /// </summary>
        public static LinePricingResult CalculateFromUnitPrice(
            decimal rawQty,
            decimal countDiscount,
            decimal unitPrice,
            AgencyDeductionDefaultsDto defaults = null)
        {
            decimal netQty = CalculateNetQuantity(rawQty, countDiscount, out decimal cleanDisc);
            decimal cleanPrice = unitPrice < 0m ? 0m : Math.Round(unitPrice, 4, MidpointRounding.AwayFromZero);
            decimal gross = Math.Round(netQty * cleanPrice, 2, MidpointRounding.AwayFromZero);

            return ApplyDeductions(rawQty, cleanDisc, netQty, cleanPrice, gross, defaults);
        }

        /// <summary>
        /// 2. تسعير "لفة بالإجمالي": يُثبّت الإجمالي الدقيق ويُستنتج سعر الوحدة تلقائياً بدقة 4 خانات
        /// </summary>
        public static LinePricingResult CalculateFromGrossTotal(
            decimal rawQty,
            decimal countDiscount,
            decimal enteredGrossTotal,
            AgencyDeductionDefaultsDto defaults = null)
        {
            decimal netQty = CalculateNetQuantity(rawQty, countDiscount, out decimal cleanDisc);
            decimal cleanGross = enteredGrossTotal < 0m ? 0m : Math.Round(enteredGrossTotal, 2, MidpointRounding.AwayFromZero);

            if (netQty <= 0m)
            {
                return new LinePricingResult
                {
                    RawQuantity = rawQty,
                    CountDiscount = cleanDisc,
                    NetQuantity = 0m,
                    UnitPrice = 0m,
                    GrossTotal = 0m,
                    AgencyDiscount = 0m,
                    ZakatAmount = 0m,
                    NetAmount = 0m,
                    IsLaffaFractional = false
                };
            }

            decimal unitPrice = Math.Round(cleanGross / netQty, 4, MidpointRounding.AwayFromZero);
            return ApplyDeductions(rawQty, cleanDisc, netQty, unitPrice, cleanGross, defaults);
        }

        /// <summary>
        /// 3. تسعير "لفة بالصافي": يُثبّت الصافي الدقيق ويعكس الخصومات لحساب الإجمالي وسعر الوحدة
        /// </summary>
        public static LinePricingResult CalculateFromNetAmount(
            decimal rawQty,
            decimal countDiscount,
            decimal enteredNetAmount,
            decimal existingAgency,
            decimal existingZakat,
            bool reverseFromSettings,
            AgencyDeductionDefaultsDto defaults = null)
        {
            decimal netQty = CalculateNetQuantity(rawQty, countDiscount, out decimal cleanDisc);
            decimal cleanNet = enteredNetAmount < 0m ? 0m : Math.Round(enteredNetAmount, 2, MidpointRounding.AwayFromZero);

            if (netQty <= 0m)
            {
                return new LinePricingResult
                {
                    RawQuantity = rawQty,
                    CountDiscount = cleanDisc,
                    NetQuantity = 0m,
                    UnitPrice = 0m,
                    GrossTotal = 0m,
                    AgencyDiscount = 0m,
                    ZakatAmount = 0m,
                    NetAmount = 0m,
                    IsLaffaFractional = false
                };
            }

            decimal agency;
            decimal zakat;
            decimal gross;

            if (reverseFromSettings && defaults != null)
            {
                decimal pctSum = 0m;
                decimal fixedSum = 0m;

                if (string.Equals(defaults.AgencyDiscountType, "PERCENT", StringComparison.OrdinalIgnoreCase))
                    pctSum += defaults.AgencyDiscountValue;
                else
                    fixedSum += defaults.AgencyDiscountValue;

                if (string.Equals(defaults.ZakatType, "PERCENT", StringComparison.OrdinalIgnoreCase))
                    pctSum += defaults.ZakatValue;
                else
                    fixedSum += defaults.ZakatValue;

                if (pctSum > 0m && pctSum < 100m)
                    gross = Math.Round((cleanNet + fixedSum) / (1m - (pctSum / 100m)), 2, MidpointRounding.AwayFromZero);
                else
                    gross = Math.Round(cleanNet + fixedSum, 2, MidpointRounding.AwayFromZero);

                agency = CalculateConfiguredDeduction(gross, defaults.AgencyDiscountValue, defaults.AgencyDiscountType);
                zakat = CalculateConfiguredDeduction(gross, defaults.ZakatValue, defaults.ZakatType);

                // ضبط الإجمالي بالهللة ليتطابق: الإجمالي - الوكالة - الزكاة = الصافي تماماً
                gross = Math.Round(cleanNet + agency + zakat, 2, MidpointRounding.AwayFromZero);
            }
            else
            {
                agency = existingAgency < 0m ? 0m : Math.Round(existingAgency, 2, MidpointRounding.AwayFromZero);
                zakat = existingZakat < 0m ? 0m : Math.Round(existingZakat, 2, MidpointRounding.AwayFromZero);
                gross = Math.Round(cleanNet + agency + zakat, 2, MidpointRounding.AwayFromZero);
            }

            decimal unitPrice = Math.Round(gross / netQty, 4, MidpointRounding.AwayFromZero);

            return new LinePricingResult
            {
                RawQuantity = rawQty,
                CountDiscount = cleanDisc,
                NetQuantity = netQty,
                UnitPrice = unitPrice,
                GrossTotal = gross,
                AgencyDiscount = agency,
                ZakatAmount = zakat,
                NetAmount = cleanNet,
                IsLaffaFractional = IsFractionalLaffaPrice(gross, netQty)
            };
        }

        /// <summary>
        /// 4. إعادة احتساب الصافي فقط عند تعديل الوكالة أو الزكاة يدوياً مع حفظ الإجمالي الدقيق
        /// </summary>
        public static LinePricingResult RecalculateNetWithManualDeductions(
            decimal rawQty,
            decimal countDiscount,
            decimal unitPrice,
            decimal grossTotal,
            decimal manualAgency,
            decimal manualZakat)
        {
            decimal netQty = CalculateNetQuantity(rawQty, countDiscount, out decimal cleanDisc);
            decimal cleanGross = grossTotal > 0m
                ? Math.Round(grossTotal, 2, MidpointRounding.AwayFromZero)
                : Math.Round(netQty * unitPrice, 2, MidpointRounding.AwayFromZero);

            decimal agency = manualAgency < 0m ? 0m : Math.Round(manualAgency, 2, MidpointRounding.AwayFromZero);
            decimal zakat = manualZakat < 0m ? 0m : Math.Round(manualZakat, 2, MidpointRounding.AwayFromZero);
            decimal net = Math.Round(cleanGross - agency - zakat, 2, MidpointRounding.AwayFromZero);

            return new LinePricingResult
            {
                RawQuantity = rawQty,
                CountDiscount = cleanDisc,
                NetQuantity = netQty,
                UnitPrice = unitPrice,
                GrossTotal = cleanGross,
                AgencyDiscount = agency,
                ZakatAmount = zakat,
                NetAmount = net > 0m ? net : 0m,
                IsLaffaFractional = IsFractionalLaffaPrice(cleanGross, netQty)
            };
        }

        /// <summary>
        /// يحدد هل سعر الوحدة كسري صعب القراءة (مثل 10000÷3 = 3333.3333 أو .3456) أم سعر منتهٍ واضح (مثل 11000÷4 = 2750)
        /// </summary>
        public static bool IsFractionalLaffaPrice(decimal grossTotal, decimal netQty)
        {
            if (netQty <= 0m || grossTotal <= 0m) return false;

            decimal exactPrice = grossTotal / netQty;
            decimal rounded2 = Math.Round(exactPrice, 2, MidpointRounding.AwayFromZero);
            return Math.Abs(exactPrice - rounded2) >= 0.0005m;
        }

        private static LinePricingResult ApplyDeductions(
            decimal rawQty,
            decimal cleanDisc,
            decimal netQty,
            decimal unitPrice,
            decimal gross,
            AgencyDeductionDefaultsDto defaults)
        {
            decimal agency = defaults != null
                ? CalculateConfiguredDeduction(gross, defaults.AgencyDiscountValue, defaults.AgencyDiscountType)
                : 0m;
            decimal zakat = defaults != null
                ? CalculateConfiguredDeduction(gross, defaults.ZakatValue, defaults.ZakatType)
                : 0m;
            decimal net = Math.Round(gross - agency - zakat, 2, MidpointRounding.AwayFromZero);

            return new LinePricingResult
            {
                RawQuantity = rawQty,
                CountDiscount = cleanDisc,
                NetQuantity = netQty,
                UnitPrice = unitPrice,
                GrossTotal = gross,
                AgencyDiscount = agency,
                ZakatAmount = zakat,
                NetAmount = net > 0m ? net : 0m,
                IsLaffaFractional = IsFractionalLaffaPrice(gross, netQty)
            };
        }
    }
}