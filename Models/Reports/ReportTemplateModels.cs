using System;
using System.Collections.Generic;

namespace AlRowad_ERP.Models.Reports
{
    public class ReportTemplateInfo
    {
        public string ReportCode { get; set; }
        public string FileName { get; set; }
        public string DisplayNameAr { get; set; }
        public bool IsMasterTemplate { get; set; }
        public bool IsCustomized { get; set; }
        public bool HasFactoryCopy { get; set; }
        public int BackupCount { get; set; }
        public string ActiveFullPath { get; set; }
        public string FactoryFullPath { get; set; }
        public DateTime LastModified { get; set; }
    }

    public class ReportBackupInfo
    {
        public string BackupFileName { get; set; }
        public string FullPath { get; set; }
        public DateTime CreatedAt { get; set; }
        public long SizeBytes { get; set; }
        public string ReasonLabel { get; set; }

        public string DisplayText
        {
            get
            {
                double kb = Math.Round(SizeBytes / 1024.0, 1);
                return $"{CreatedAt:yyyy/MM/dd HH:mm:ss}  ({kb} KB) - {ReasonLabel}";
            }
        }
    }

    public class ReportValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; } = new List<string>();
        public List<string> Warnings { get; } = new List<string>();

        public string GetSummaryText()
        {
            var lines = new List<string>();
            if (Errors.Count > 0)
            {
                lines.Add("أخطاء تمنع اعتماد التقرير:");
                foreach (string e in Errors) lines.Add("• " + e);
            }
            if (Warnings.Count > 0)
            {
                if (lines.Count > 0) lines.Add(string.Empty);
                lines.Add("ملاحظات تصميمية:");
                foreach (string w in Warnings) lines.Add("• " + w);
            }
            return string.Join(Environment.NewLine, lines);
        }
    }

    public class VisualBandModel
    {
        public string BandId { get; set; }
        public string Title { get; set; }
        public string ContainerType { get; set; } // Body, PageHeader, PageFooter, RowRectangle
        public double WidthCm { get; set; }
        public double HeightCm { get; set; }
        public string XmlTargetName { get; set; }
        public int RowIndex { get; set; } = -1;
        public string TablixName { get; set; }
        public List<VisualElementModel> Elements { get; } = new List<VisualElementModel>();
    }

    public class VisualElementModel
    {
        public string Name { get; set; }
        public string ElementType { get; set; } // Textbox, Line, Image
        public double LeftCm { get; set; }
        public double TopCm { get; set; }
        public double WidthCm { get; set; }
        public double HeightCm { get; set; }

        public string ValueText { get; set; }
        public bool IsExpression { get; set; }
        public bool IsHidden { get; set; }
        public bool HasDynamicVisibility { get; set; }

        public string FontFamily { get; set; }
        public double FontSizePt { get; set; }
        public bool IsBold { get; set; }
        public string ForeColorHex { get; set; }
        public string BackColorHex { get; set; }
        public string BorderColorHex { get; set; }
        public string BorderStyle { get; set; }
        public string TextAlign { get; set; }
        public string VerticalAlign { get; set; }
        public bool IsRtl { get; set; }
    }
}
