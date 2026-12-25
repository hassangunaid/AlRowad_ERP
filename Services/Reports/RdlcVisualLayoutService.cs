using AlRowad_ERP.Models.Reports;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace AlRowad_ERP.Services.Reports
{
    public static class RdlcVisualLayoutService
    {
        public static List<VisualBandModel> LoadVisualBands(string rdlcFullPath, out double reportWidthCm)
        {
            var bands = new List<VisualBandModel>();
            reportWidthCm = 18.7;

            if (string.IsNullOrWhiteSpace(rdlcFullPath) || !File.Exists(rdlcFullPath))
                return bands;

            var doc = new XmlDocument();
            doc.Load(rdlcFullPath);

            string ns = doc.DocumentElement.NamespaceURI;
            var nsm = new XmlNamespaceManager(doc.NameTable);
            nsm.AddNamespace("r", ns);

            XmlNode secWidthNode = doc.SelectSingleNode("//r:ReportSection/r:Width", nsm)
                ?? doc.SelectSingleNode("/r:Report/r:Width", nsm);
            if (secWidthNode != null)
            {
                double parsed = ReportTemplateManagerService.ParseDimensionToCm(secWidthNode.InnerText);
                if (parsed > 1.0) reportWidthCm = parsed;
            }

            // 1) ترويسة الصفحة (تظهر في Rpt_Master و Rpt_Master_Landscape)
            XmlNode pageHeader = doc.SelectSingleNode("//r:Page/r:PageHeader", nsm);
            if (pageHeader != null)
            {
                var band = new VisualBandModel
                {
                    BandId = "PageHeader",
                    Title = "ترويسة الصفحة (الشعار وبيانات المنشأة)",
                    ContainerType = "PageHeader",
                    WidthCm = reportWidthCm,
                    HeightCm = ReadDimension(pageHeader.SelectSingleNode("r:Height", nsm), 4.0)
                };
                PopulateElements(pageHeader.SelectSingleNode("r:ReportItems", nsm), nsm, band.Elements);
                if (band.Elements.Count > 0) bands.Add(band);
            }

            // 2) العناصر الحرة المباشرة في جسم التقرير (مثل شريط الفلاتر والعناوين العليا)
            XmlNode bodyNode = doc.SelectSingleNode("//r:Body", nsm);
            if (bodyNode != null)
            {
                var bodyBand = new VisualBandModel
                {
                    BandId = "Body",
                    Title = "عناصر جسم التقرير العليا (شريط الفلاتر والعناوين)",
                    ContainerType = "Body",
                    WidthCm = reportWidthCm,
                    HeightCm = ReadDimension(bodyNode.SelectSingleNode("r:Height", nsm), 3.0)
                };
                PopulateElements(bodyNode.SelectSingleNode("r:ReportItems", nsm), nsm, bodyBand.Elements);
                if (bodyBand.Elements.Count > 0) bands.Add(bodyBand);
            }

            // 3) شرائط الصفوف الحرة (Rectangle) داخل الجداول المفكوكة
            XmlNodeList tablixes = doc.SelectNodes("//r:Body/r:ReportItems/r:Tablix", nsm);
            if (tablixes != null)
            {
                foreach (XmlNode tablix in tablixes)
                {
                    string tablixName = tablix.Attributes?["Name"]?.Value ?? "Tablix";
                    double tablixW = ReadDimension(tablix.SelectSingleNode("r:Width", nsm), reportWidthCm);
                    XmlNodeList rows = tablix.SelectNodes("r:TablixBody/r:TablixRows/r:TablixRow", nsm);
                    if (rows == null) continue;

                    for (int r = 0; r < rows.Count; r++)
                    {
                        XmlNode row = rows[r];
                        XmlNode rect = row.SelectSingleNode("r:TablixCells/r:TablixCell[1]/r:CellContents/r:Rectangle", nsm);
                        if (rect == null) continue;

                        string rectName = rect.Attributes?["Name"]?.Value ?? $"Row_{r + 1}";
                        double rowH = ReadDimension(row.SelectSingleNode("r:Height", nsm), 0.65);

                        var rowBand = new VisualBandModel
                        {
                            BandId = $"Tablix:{tablixName}:Row:{r}",
                            ContainerType = "RowRectangle",
                            TablixName = tablixName,
                            RowIndex = r,
                            XmlTargetName = rectName,
                            WidthCm = tablixW,
                            HeightCm = rowH
                        };

                        PopulateElements(rect.SelectSingleNode("r:ReportItems", nsm), nsm, rowBand.Elements);
                        if (rowBand.Elements.Count > 0)
                        {
                            rowBand.Title = BuildRowFriendlyTitle(tablixName, r + 1, rowBand.Elements);
                            bands.Add(rowBand);
                        }
                    }
                }
            }

            // 4) تذييل الصفحة
            XmlNode pageFooter = doc.SelectSingleNode("//r:Page/r:PageFooter", nsm);
            if (pageFooter != null)
            {
                var band = new VisualBandModel
                {
                    BandId = "PageFooter",
                    Title = "تذييل الصفحة (تاريخ الطباعة وأرقام الصفحات)",
                    ContainerType = "PageFooter",
                    WidthCm = reportWidthCm,
                    HeightCm = ReadDimension(pageFooter.SelectSingleNode("r:Height", nsm), 1.2)
                };
                PopulateElements(pageFooter.SelectSingleNode("r:ReportItems", nsm), nsm, band.Elements);
                if (band.Elements.Count > 0) bands.Add(band);
            }

            return bands;
        }

        public static string SaveVisualBandsToTempFile(
            string sourceRdlcPath,
            List<VisualBandModel> bands,
            double reportWidthCm)
        {
            var doc = new XmlDocument();
            doc.PreserveWhitespace = false;
            doc.Load(sourceRdlcPath);

            string ns = doc.DocumentElement.NamespaceURI;
            var nsm = new XmlNamespaceManager(doc.NameTable);
            nsm.AddNamespace("r", ns);

            foreach (VisualBandModel band in bands)
            {
                XmlNode reportItemsNode = null;
                XmlNode heightParentNode = null;

                if (band.ContainerType == "PageHeader")
                {
                    XmlNode hdr = doc.SelectSingleNode("//r:Page/r:PageHeader", nsm);
                    heightParentNode = hdr;
                    reportItemsNode = hdr?.SelectSingleNode("r:ReportItems", nsm);
                }
                else if (band.ContainerType == "PageFooter")
                {
                    XmlNode ftr = doc.SelectSingleNode("//r:Page/r:PageFooter", nsm);
                    heightParentNode = ftr;
                    reportItemsNode = ftr?.SelectSingleNode("r:ReportItems", nsm);
                }
                else if (band.ContainerType == "Body")
                {
                    XmlNode body = doc.SelectSingleNode("//r:Body", nsm);
                    heightParentNode = body;
                    reportItemsNode = body?.SelectSingleNode("r:ReportItems", nsm);
                }
                else if (band.ContainerType == "RowRectangle" && band.RowIndex >= 0)
                {
                    string xpath = $"//r:Body/r:ReportItems/r:Tablix[@Name='{EscapeXPath(band.TablixName)}']/r:TablixBody/r:TablixRows/r:TablixRow[{band.RowIndex + 1}]";
                    XmlNode row = doc.SelectSingleNode(xpath, nsm);
                    heightParentNode = row;
                    reportItemsNode = row?.SelectSingleNode("r:TablixCells/r:TablixCell[1]/r:CellContents/r:Rectangle/r:ReportItems", nsm);
                }

                if (reportItemsNode == null) continue;

                // تحديث ارتفاع الشريط بأمان (دون تقليص Body أقل من أدنى عنصر فيه)
                if (heightParentNode != null && band.HeightCm > 0.15)
                {
                    double targetHeight = band.HeightCm;
                    if (band.ContainerType == "Body")
                    {
                        double currentBodyH = ReadDimension(heightParentNode.SelectSingleNode("r:Height", nsm), targetHeight);
                        if (targetHeight < currentBodyH) targetHeight = currentBodyH;
                    }
                    SetChildText(doc, heightParentNode, "Height", ReportTemplateManagerService.FormatCm(targetHeight), ns, nsm);
                }

                foreach (VisualElementModel el in band.Elements)
                {
                    XmlNode elNode = reportItemsNode.SelectSingleNode($"r:{el.ElementType}[@Name='{EscapeXPath(el.Name)}']", nsm);
                    if (elNode == null) continue;

                    SetChildText(doc, elNode, "Left", ReportTemplateManagerService.FormatCm(el.LeftCm), ns, nsm);
                    SetChildText(doc, elNode, "Top", ReportTemplateManagerService.FormatCm(el.TopCm), ns, nsm);
                    SetChildText(doc, elNode, "Width", ReportTemplateManagerService.FormatCm(Math.Max(0.1, el.WidthCm)), ns, nsm);

                    double hVal = el.ElementType == "Line" ? Math.Max(0.0, el.HeightCm) : Math.Max(0.15, el.HeightCm);
                    SetChildText(doc, elNode, "Height", ReportTemplateManagerService.FormatCm(hVal), ns, nsm);

                    // تحديث الإخفاء فقط إذا لم يكن مربوطاً بمعادلة ديناميكية
                    if (!el.HasDynamicVisibility)
                    {
                        ApplyStaticVisibility(doc, elNode, el.IsHidden, ns, nsm);
                    }

                    if (el.ElementType == "Textbox")
                    {
                        ApplyTextboxProperties(doc, elNode, el, ns, nsm);
                    }
                    else if (el.ElementType == "Line")
                    {
                        XmlNode styleNode = EnsureChild(doc, elNode, "Style", ns, nsm);
                        XmlNode borderNode = EnsureChild(doc, styleNode, "Border", ns, nsm);
                        if (!string.IsNullOrWhiteSpace(el.BorderColorHex))
                            SetStyleLeafSafe(doc, borderNode, "Color", el.BorderColorHex, ns, nsm);
                        if (!string.IsNullOrWhiteSpace(el.BorderStyle))
                            SetStyleLeafSafe(doc, borderNode, "Style", el.BorderStyle, ns, nsm);
                    }
                }
            }

            string tempDir = Path.Combine(Path.GetTempPath(), "AlRowad_VisualDesigner");
            if (!Directory.Exists(tempDir)) Directory.CreateDirectory(tempDir);

            string tempFile = Path.Combine(
                tempDir,
                Path.GetFileNameWithoutExtension(sourceRdlcPath) + "_Visual_" + DateTime.Now.ToString("HHmmssfff", CultureInfo.InvariantCulture) + ".rdlc");

            var ws = new XmlWriterSettings
            {
                Indent = true,
                Encoding = new UTF8Encoding(true)
            };
            using (XmlWriter xw = XmlWriter.Create(tempFile, ws))
            {
                doc.Save(xw);
            }

            return tempFile;
        }

        private static void PopulateElements(XmlNode reportItemsNode, XmlNamespaceManager nsm, List<VisualElementModel> target)
        {
            if (reportItemsNode == null) return;

            foreach (XmlNode child in reportItemsNode.ChildNodes)
            {
                if (child.NodeType != XmlNodeType.Element) continue;
                string type = child.LocalName;
                if (type != "Textbox" && type != "Line" && type != "Image") continue;

                string name = child.Attributes?["Name"]?.Value;
                if (string.IsNullOrWhiteSpace(name)) continue;

                var el = new VisualElementModel
                {
                    Name = name,
                    ElementType = type,
                    LeftCm = ReadDimension(child.SelectSingleNode("r:Left", nsm), 0.0),
                    TopCm = ReadDimension(child.SelectSingleNode("r:Top", nsm), 0.0),
                    WidthCm = ReadDimension(child.SelectSingleNode("r:Width", nsm), 2.0),
                    HeightCm = ReadDimension(child.SelectSingleNode("r:Height", nsm), type == "Line" ? 0.0 : 0.6),
                    FontFamily = "Tahoma",
                    FontSizePt = 8.5,
                    ForeColorHex = "#111827",
                    BackColorHex = string.Empty,
                    BorderColorHex = "#CBD5E1",
                    BorderStyle = "None",
                    TextAlign = "Right",
                    VerticalAlign = "Middle",
                    IsRtl = false
                };

                XmlNode hiddenNode = child.SelectSingleNode("r:Visibility/r:Hidden", nsm);
                if (hiddenNode != null)
                {
                    string hText = hiddenNode.InnerText.Trim();
                    if (hText.StartsWith("="))
                    {
                        el.HasDynamicVisibility = true;
                        el.IsHidden = false;
                    }
                    else
                    {
                        el.IsHidden = string.Equals(hText, "true", StringComparison.OrdinalIgnoreCase);
                    }
                }

                XmlNode styleNode = child.SelectSingleNode("r:Style", nsm);
                if (styleNode != null)
                {
                    string bg = styleNode.SelectSingleNode("r:BackgroundColor", nsm)?.InnerText?.Trim();
                    if (!string.IsNullOrWhiteSpace(bg) && !bg.StartsWith("=")) el.BackColorHex = bg;

                    string bStyle = styleNode.SelectSingleNode("r:Border/r:Style", nsm)?.InnerText?.Trim();
                    if (!string.IsNullOrWhiteSpace(bStyle) && !bStyle.StartsWith("=")) el.BorderStyle = bStyle;

                    string bColor = styleNode.SelectSingleNode("r:Border/r:Color", nsm)?.InnerText?.Trim();
                    if (!string.IsNullOrWhiteSpace(bColor) && !bColor.StartsWith("=")) el.BorderColorHex = bColor;

                    string vAlign = styleNode.SelectSingleNode("r:VerticalAlign", nsm)?.InnerText?.Trim();
                    if (!string.IsNullOrWhiteSpace(vAlign)) el.VerticalAlign = vAlign;

                    string dir = styleNode.SelectSingleNode("r:Direction", nsm)?.InnerText?.Trim();
                    el.IsRtl = string.Equals(dir, "RTL", StringComparison.OrdinalIgnoreCase);
                }

                if (type == "Textbox")
                {
                    XmlNode para = child.SelectSingleNode("r:Paragraphs/r:Paragraph[1]", nsm);
                    XmlNode textRun = para?.SelectSingleNode("r:TextRuns/r:TextRun[1]", nsm);

                    string val = textRun?.SelectSingleNode("r:Value", nsm)?.InnerText ?? string.Empty;
                    el.ValueText = val;
                    el.IsExpression = val.TrimStart().StartsWith("=");

                    string align = para?.SelectSingleNode("r:Style/r:TextAlign", nsm)?.InnerText?.Trim();
                    if (!string.IsNullOrWhiteSpace(align)) el.TextAlign = align;

                    XmlNode trStyle = textRun?.SelectSingleNode("r:Style", nsm);
                    if (trStyle != null)
                    {
                        string ff = trStyle.SelectSingleNode("r:FontFamily", nsm)?.InnerText?.Trim();
                        if (!string.IsNullOrWhiteSpace(ff)) el.FontFamily = ff;

                        string fs = trStyle.SelectSingleNode("r:FontSize", nsm)?.InnerText?.Trim();
                        if (!string.IsNullOrWhiteSpace(fs))
                        {
                            Match fm = Regex.Match(fs, @"([0-9]+(?:\.[0-9]+)?)");
                            if (fm.Success) el.FontSizePt = double.Parse(fm.Groups[1].Value, CultureInfo.InvariantCulture);
                        }

                        string fw = trStyle.SelectSingleNode("r:FontWeight", nsm)?.InnerText?.Trim();
                        if (!string.IsNullOrWhiteSpace(fw) && !fw.StartsWith("="))
                            el.IsBold = string.Equals(fw, "Bold", StringComparison.OrdinalIgnoreCase);

                        string fc = trStyle.SelectSingleNode("r:Color", nsm)?.InnerText?.Trim();
                        if (!string.IsNullOrWhiteSpace(fc) && !fc.StartsWith("=")) el.ForeColorHex = fc;
                    }
                }
                else if (type == "Image")
                {
                    el.ValueText = "[شعار / صورة]";
                    el.IsExpression = true;
                }
                else if (type == "Line")
                {
                    el.ValueText = "[خط فاصل]";
                    el.IsExpression = true;
                }

                target.Add(el);
            }
        }

        private static void ApplyTextboxProperties(
            XmlDocument doc,
            XmlNode tbNode,
            VisualElementModel el,
            string ns,
            XmlNamespaceManager nsm)
        {
            XmlNode para = tbNode.SelectSingleNode("r:Paragraphs/r:Paragraph[1]", nsm);
            if (para != null)
            {
                XmlNode pStyle = EnsureChild(doc, para, "Style", ns, nsm);
                if (!string.IsNullOrWhiteSpace(el.TextAlign))
                    SetStyleLeafSafe(doc, pStyle, "TextAlign", el.TextAlign, ns, nsm);

                XmlNode textRun = para.SelectSingleNode("r:TextRuns/r:TextRun[1]", nsm);
                if (textRun != null)
                {
                    // تعديل النص الثابت فقط دون المساس بأي معادلة تبدأ بـ =
                    if (!el.IsExpression)
                    {
                        XmlNode valNode = textRun.SelectSingleNode("r:Value", nsm);
                        if (valNode != null && !valNode.InnerText.TrimStart().StartsWith("="))
                        {
                            valNode.InnerText = el.ValueText ?? string.Empty;
                        }
                    }

                    XmlNode trStyle = EnsureChild(doc, textRun, "Style", ns, nsm);
                    if (!string.IsNullOrWhiteSpace(el.FontFamily))
                        SetStyleLeafSafe(doc, trStyle, "FontFamily", el.FontFamily, ns, nsm);

                    if (el.FontSizePt >= 5.0 && el.FontSizePt <= 48.0)
                        SetStyleLeafSafe(doc, trStyle, "FontSize", el.FontSizePt.ToString("0.#", CultureInfo.InvariantCulture) + "pt", ns, nsm);

                    SetStyleLeafSafe(doc, trStyle, "FontWeight", el.IsBold ? "Bold" : "Normal", ns, nsm);

                    if (!string.IsNullOrWhiteSpace(el.ForeColorHex))
                        SetStyleLeafSafe(doc, trStyle, "Color", el.ForeColorHex, ns, nsm);
                }
            }

            XmlNode tbStyle = EnsureChild(doc, tbNode, "Style", ns, nsm);

            if (!string.IsNullOrWhiteSpace(el.BackColorHex))
            {
                SetStyleLeafSafe(doc, tbStyle, "BackgroundColor", el.BackColorHex, ns, nsm);
            }
            else
            {
                XmlNode bgNode = tbStyle.SelectSingleNode("r:BackgroundColor", nsm);
                if (bgNode != null && !bgNode.InnerText.TrimStart().StartsWith("="))
                    tbStyle.RemoveChild(bgNode);
            }

            if (!string.IsNullOrWhiteSpace(el.VerticalAlign))
                SetStyleLeafSafe(doc, tbStyle, "VerticalAlign", el.VerticalAlign, ns, nsm);

            if (el.IsRtl)
                SetStyleLeafSafe(doc, tbStyle, "Direction", "RTL", ns, nsm);
            else
            {
                XmlNode dirNode = tbStyle.SelectSingleNode("r:Direction", nsm);
                if (dirNode != null) tbStyle.RemoveChild(dirNode);
            }

            XmlNode borderNode = EnsureChild(doc, tbStyle, "Border", ns, nsm);
            if (!string.IsNullOrWhiteSpace(el.BorderStyle))
                SetStyleLeafSafe(doc, borderNode, "Style", el.BorderStyle, ns, nsm);
            if (!string.IsNullOrWhiteSpace(el.BorderColorHex) && !string.Equals(el.BorderStyle, "None", StringComparison.OrdinalIgnoreCase))
                SetStyleLeafSafe(doc, borderNode, "Color", el.BorderColorHex, ns, nsm);
        }

        private static void ApplyStaticVisibility(XmlDocument doc, XmlNode elNode, bool isHidden, string ns, XmlNamespaceManager nsm)
        {
            XmlNode visNode = elNode.SelectSingleNode("r:Visibility", nsm);
            if (isHidden)
            {
                if (visNode == null)
                {
                    visNode = doc.CreateElement("Visibility", ns);
                    elNode.AppendChild(visNode);
                }
                SetChildText(doc, visNode, "Hidden", "true", ns, nsm);
            }
            else if (visNode != null)
            {
                XmlNode hidNode = visNode.SelectSingleNode("r:Hidden", nsm);
                if (hidNode != null && !hidNode.InnerText.TrimStart().StartsWith("="))
                {
                    elNode.RemoveChild(visNode);
                }
            }
        }

        private static void SetStyleLeafSafe(XmlDocument doc, XmlNode parent, string childName, string value, string ns, XmlNamespaceManager nsm)
        {
            XmlNode node = parent.SelectSingleNode("r:" + childName, nsm);
            if (node != null && node.InnerText.TrimStart().StartsWith("="))
                return; // حماية التنسيقات الشرطية الديناميكية (=IIf...)

            if (node == null)
            {
                node = doc.CreateElement(childName, ns);
                parent.AppendChild(node);
            }
            node.InnerText = value;
        }

        private static void SetChildText(XmlDocument doc, XmlNode parent, string childName, string value, string ns, XmlNamespaceManager nsm)
        {
            XmlNode node = parent.SelectSingleNode("r:" + childName, nsm);
            if (node == null)
            {
                node = doc.CreateElement(childName, ns);
                parent.AppendChild(node);
            }
            node.InnerText = value;
        }

        private static XmlNode EnsureChild(XmlDocument doc, XmlNode parent, string childName, string ns, XmlNamespaceManager nsm)
        {
            XmlNode node = parent.SelectSingleNode("r:" + childName, nsm);
            if (node == null)
            {
                node = doc.CreateElement(childName, ns);
                parent.AppendChild(node);
            }
            return node;
        }

        private static double ReadDimension(XmlNode node, double fallback)
        {
            if (node == null) return fallback;
            double v = ReportTemplateManagerService.ParseDimensionToCm(node.InnerText);
            return v > 0 ? v : fallback;
        }

        private static string BuildRowFriendlyTitle(string tablixName, int rowNum, List<VisualElementModel> items)
        {
            string sample = string.Empty;
            foreach (var it in items)
            {
                if (!string.IsNullOrWhiteSpace(it.ValueText) && !it.IsExpression)
                {
                    sample = it.ValueText.Trim();
                    break;
                }
            }
            if (string.IsNullOrWhiteSpace(sample) && items.Count > 0)
            {
                sample = SimplifyExpressionForDisplay(items[0].ValueText);
            }
            if (sample.Length > 26) sample = sample.Substring(0, 26) + "...";

            return string.IsNullOrWhiteSpace(sample)
                ? $"شريط ({tablixName}) - صف {rowNum}"
                : $"صف {rowNum}: {sample}";
        }

        public static string SimplifyExpressionForDisplay(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
            string trimmed = raw.Trim();
            if (!trimmed.StartsWith("=")) return trimmed;

            Match mField = Regex.Match(trimmed, @"Fields!([A-Za-z0-9_]+)\.Value");
            if (mField.Success) return "[" + mField.Groups[1].Value + "]";

            Match mParam = Regex.Match(trimmed, @"Parameters!([A-Za-z0-9_]+)\.Value");
            if (mParam.Success) return "{" + mParam.Groups[1].Value + "}";

            if (trimmed.IndexOf("Sum(", StringComparison.OrdinalIgnoreCase) >= 0) return "[مجموع]";
            if (trimmed.IndexOf("Globals!PageNumber", StringComparison.OrdinalIgnoreCase) >= 0) return "[رقم الصفحة]";

            return "[معادلة]";
        }

        private static string EscapeXPath(string val)
        {
            return (val ?? string.Empty).Replace("'", string.Empty);
        }
    }
}