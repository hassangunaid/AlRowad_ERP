using System.Drawing;
using System.Drawing.Drawing2D;

namespace AlRowad_ERP.UI.Infrastructure
{
    /// <summary>
    /// مولّد الأيقونات الرسومية لنظام الرواد ERP بنمط الأونكس (أزرار الاختصارات وشجرة الشاشات)
    /// </summary>
    public static class OnyxIconFactory
    {
        private static Graphics CreateHighQualityGraphics(Bitmap bmp)
        {
            var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(Color.Transparent);
            return g;
        }

        public static Bitmap CreateAboutIcon(int size = 24)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            {
                using (var brush = new SolidBrush(Color.FromArgb(12, 94, 168)))
                    g.FillEllipse(brush, 2, 2, size - 4, size - 4);
                using (var pen = new Pen(Color.FromArgb(8, 66, 122), 1.2f))
                    g.DrawEllipse(pen, 2, 2, size - 4, size - 4);
                using (var font = new Font("Georgia", size * 0.56f, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var txtBrush = new SolidBrush(Color.White))
                    g.DrawString("i", font, txtBrush, new RectangleF(0, 1, size, size), sf);
            }
            return bmp;
        }

        public static Bitmap CreateExitIcon(int size = 24)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            {
                // باب أزرق على اليمين
                using (var doorBrush = new SolidBrush(Color.FromArgb(20, 88, 160)))
                    g.FillRectangle(doorBrush, size * 0.45f, 3, size * 0.42f, size - 6);
                using (var doorLeaf = new SolidBrush(Color.FromArgb(56, 142, 219)))
                    g.FillPolygon(doorLeaf, new[]
                    {
                        new PointF(size * 0.52f, 5),
                        new PointF(size * 0.84f, 3),
                        new PointF(size * 0.84f, size - 3),
                        new PointF(size * 0.52f, size - 5)
                    });

                // سهم خروج أحمر لليسار
                using (var arrowPen = new Pen(Color.FromArgb(220, 38, 38), 2.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    float midY = size * 0.5f;
                    g.DrawLine(arrowPen, size * 0.56f, midY, 4f, midY);
                    g.DrawLine(arrowPen, 4f, midY, 9f, midY - 4.5f);
                    g.DrawLine(arrowPen, 4f, midY, 9f, midY + 4.5f);
                }
            }
            return bmp;
        }

        public static Bitmap CreateSwitchUserIcon(int size = 24)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            {
                // باب أزرق على اليمين
                using (var doorBrush = new SolidBrush(Color.FromArgb(20, 88, 160)))
                    g.FillRectangle(doorBrush, size * 0.46f, 3, size * 0.40f, size - 6);
                using (var doorLeaf = new SolidBrush(Color.FromArgb(56, 142, 219)))
                    g.FillPolygon(doorLeaf, new[]
                    {
                        new PointF(size * 0.54f, 5),
                        new PointF(size * 0.84f, 3),
                        new PointF(size * 0.84f, size - 3),
                        new PointF(size * 0.54f, size - 5)
                    });

                // سهم دخول أخضر لليمين
                using (var arrowPen = new Pen(Color.FromArgb(22, 163, 74), 2.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    float midY = size * 0.5f;
                    g.DrawLine(arrowPen, 3f, midY, size * 0.58f, midY);
                    g.DrawLine(arrowPen, size * 0.58f, midY, size * 0.36f, midY - 4.5f);
                    g.DrawLine(arrowPen, size * 0.58f, midY, size * 0.36f, midY + 4.5f);
                }
            }
            return bmp;
        }

        public static Bitmap CreateLockIcon(int size = 24)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            {
                // حلقة ذهبية دائرية حول القفل
                using (var arcPen = new Pen(Color.FromArgb(234, 179, 8), 2.2f))
                    g.DrawArc(arcPen, 2.5f, 2.5f, size - 5f, size - 5f, 25, 295);

                // قوس القفل
                float cx = size * 0.5f;
                using (var shacklePen = new Pen(Color.FromArgb(15, 76, 145), 2f))
                    g.DrawArc(shacklePen, cx - 3.5f, 5.5f, 7f, 7f, 180, 180);

                // جسم القفل
                using (var lockBrush = new SolidBrush(Color.FromArgb(20, 88, 160)))
                    g.FillRectangle(lockBrush, cx - 5f, 10.5f, 10f, 8f);
                using (var dotBrush = new SolidBrush(Color.FromArgb(250, 204, 21)))
                    g.FillEllipse(dotBrush, cx - 1.3f, 13f, 2.6f, 3f);
            }
            return bmp;
        }

        public static Bitmap CreateFavoritesStarIcon(int size = 24)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            {
                PointF[] star = new PointF[10];
                float cx = size / 2f;
                float cy = size / 2f + 0.5f;
                float outerR = size * 0.42f;
                float innerR = size * 0.19f;
                for (int i = 0; i < 10; i++)
                {
                    double angle = -System.Math.PI / 2.0 + i * System.Math.PI / 5.0;
                    float r = (i % 2 == 0) ? outerR : innerR;
                    star[i] = new PointF(cx + (float)(r * System.Math.Cos(angle)), cy + (float)(r * System.Math.Sin(angle)));
                }
                using (var fill = new SolidBrush(Color.FromArgb(250, 204, 21)))
                    g.FillPolygon(fill, star);
                using (var pen = new Pen(Color.FromArgb(202, 138, 4), 1.3f))
                    g.DrawPolygon(pen, star);
            }
            return bmp;
        }

        public static Bitmap CreateRefreshIcon(int size = 24)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            {
                using (var pen = new Pen(Color.FromArgb(30, 64, 175), 2.3f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    g.DrawArc(pen, 4, 4, size - 8, size - 8, 30, 140);
                    g.DrawArc(pen, 4, 4, size - 8, size - 8, 210, 140);
                }
                using (var brush = new SolidBrush(Color.FromArgb(30, 64, 175)))
                {
                    g.FillPolygon(brush, new[] { new PointF(size - 5, 6), new PointF(size - 10, 5), new PointF(size - 6, 11) });
                    g.FillPolygon(brush, new[] { new PointF(5, size - 6), new PointF(10, size - 5), new PointF(6, size - 11) });
                }
            }
            return bmp;
        }

        public static Bitmap CreateAlertsIcon(int size = 24)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            {
                float cx = size * 0.5f;
                using (var bulbBrush = new SolidBrush(Color.FromArgb(250, 204, 21)))
                    g.FillEllipse(bulbBrush, cx - 5.5f, 3.5f, 11f, 11f);
                using (var bulbPen = new Pen(Color.FromArgb(202, 138, 4), 1.3f))
                    g.DrawEllipse(bulbPen, cx - 5.5f, 3.5f, 11f, 11f);
                using (var baseBrush = new SolidBrush(Color.FromArgb(100, 116, 139)))
                    g.FillRectangle(baseBrush, cx - 3.5f, 14.5f, 7f, 4.5f);
                using (var rayPen = new Pen(Color.FromArgb(245, 158, 11), 1.5f))
                {
                    g.DrawLine(rayPen, 3, 8, 5, 9);
                    g.DrawLine(rayPen, size - 3, 8, size - 5, 9);
                }
            }
            return bmp;
        }

        /// <summary>
        /// أيقونة الكتاب الأزرق لعُقد وحدات الشجرة الرئيسية (مطابقة لأيقونة الأونكس)
        /// </summary>
        public static Bitmap CreateTreeBookIcon(bool isSubGroup, int size = 18)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            {
                Color coverColor = isSubGroup ? Color.FromArgb(29, 78, 216) : Color.FromArgb(15, 45, 115);
                Color spineColor = isSubGroup ? Color.FromArgb(30, 64, 175) : Color.FromArgb(10, 28, 74);

                // جسم الكتاب المائل بنمط الأونكس
                PointF[] cover =
                {
                    new PointF(4, 2),
                    new PointF(size - 2, 5),
                    new PointF(size - 4, size - 3),
                    new PointF(2, size - 6)
                };
                using (var b = new SolidBrush(coverColor))
                    g.FillPolygon(b, cover);

                // صفحات بيضاء على الحافة السفلية
                PointF[] pages =
                {
                    new PointF(2, size - 6),
                    new PointF(size - 4, size - 3),
                    new PointF(size - 4, size - 1),
                    new PointF(2, size - 4)
                };
                using (var p = new SolidBrush(Color.White))
                    g.FillPolygon(p, pages);

                // حد الغلاف وشارة صفراء صغيرة
                using (var pen = new Pen(spineColor, 1f))
                    g.DrawPolygon(pen, cover);
                using (var mark = new SolidBrush(Color.FromArgb(250, 204, 21)))
                    g.FillRectangle(mark, size * 0.42f, size * 0.34f, 3.2f, 2.2f);
            }
            return bmp;
        }

        /// <summary>
        /// أيقونة شاشة/مستند مصغّر لعُقد الشاشات الفرعية في الشجرة
        /// </summary>
        public static Bitmap CreateTreeScreenIcon(int size = 18)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            {
                using (var fill = new SolidBrush(Color.White))
                    g.FillRectangle(fill, 2, 3, size - 4, size - 6);
                using (var hdr = new SolidBrush(Color.FromArgb(37, 99, 235)))
                    g.FillRectangle(hdr, 2, 3, size - 4, 4);
                using (var border = new Pen(Color.FromArgb(30, 58, 138), 1.1f))
                    g.DrawRectangle(border, 2, 3, size - 4, size - 6);
                using (var linePen = new Pen(Color.FromArgb(148, 163, 184), 1f))
                {
                    g.DrawLine(linePen, 4, 9, size - 5, 9);
                    g.DrawLine(linePen, 4, 12, size - 6, 12);
                }
            }
            return bmp;
        }

        public static Bitmap CreateNewDocIcon(int size = 24)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            {
                using (var fill = new SolidBrush(Color.White))
                    g.FillRectangle(fill, 4, 2, size - 10, size - 4);
                using (var pen = new Pen(Color.FromArgb(30, 64, 175), 1.5f))
                    g.DrawRectangle(pen, 4, 2, size - 10, size - 4);
                using (var badge = new SolidBrush(Color.FromArgb(22, 163, 74)))
                    g.FillEllipse(badge, size - 11, size - 11, 9, 9);
                using (var plus = new Pen(Color.White, 1.8f))
                {
                    g.DrawLine(plus, size - 6.5f, size - 9, size - 6.5f, size - 4);
                    g.DrawLine(plus, size - 9, size - 6.5f, size - 4, size - 6.5f);
                }
            }
            return bmp;
        }

        public static Bitmap CreateAddFromIcon(int size = 24)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            {
                using (var backFill = new SolidBrush(Color.FromArgb(224, 242, 254)))
                    g.FillRectangle(backFill, 7, 2, size - 10, size - 8);
                using (var backPen = new Pen(Color.FromArgb(14, 116, 144), 1.3f))
                    g.DrawRectangle(backPen, 7, 2, size - 10, size - 8);
                using (var frontFill = new SolidBrush(Color.White))
                    g.FillRectangle(frontFill, 3, 6, size - 10, size - 8);
                using (var frontPen = new Pen(Color.FromArgb(29, 78, 216), 1.5f))
                    g.DrawRectangle(frontPen, 3, 6, size - 10, size - 8);
            }
            return bmp;
        }

        public static Bitmap CreateEditDocIcon(int size = 24)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            {
                using (var fill = new SolidBrush(Color.White))
                    g.FillRectangle(fill, 3, 3, size - 8, size - 6);
                using (var pen = new Pen(Color.FromArgb(30, 64, 175), 1.4f))
                    g.DrawRectangle(pen, 3, 3, size - 8, size - 6);
                using (var pencil = new Pen(Color.FromArgb(217, 119, 6), 2.8f) { StartCap = LineCap.Round, EndCap = LineCap.Triangle })
                    g.DrawLine(pencil, size - 4, 6, 9, size - 6);
            }
            return bmp;
        }

        public static Bitmap CreateSearchDocIcon(int size = 24)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            {
                using (var lensFill = new SolidBrush(Color.FromArgb(224, 242, 254)))
                    g.FillEllipse(lensFill, 3, 3, size - 10, size - 10);
                using (var lensPen = new Pen(Color.FromArgb(15, 118, 110), 2f))
                    g.DrawEllipse(lensPen, 3, 3, size - 10, size - 10);
                using (var handle = new Pen(Color.FromArgb(30, 41, 59), 2.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawLine(handle, size - 9, size - 9, size - 3, size - 3);
            }
            return bmp;
        }

        public static Bitmap CreateSaveDocIcon(int size = 24)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            {
                using (var body = new SolidBrush(Color.FromArgb(21, 128, 61)))
                    g.FillRectangle(body, 3, 3, size - 6, size - 6);
                using (var border = new Pen(Color.FromArgb(20, 83, 45), 1.3f))
                    g.DrawRectangle(border, 3, 3, size - 6, size - 6);
                using (var top = new SolidBrush(Color.White))
                    g.FillRectangle(top, 6, 4, size - 12, 6);
                using (var label = new SolidBrush(Color.FromArgb(240, 253, 244)))
                    g.FillRectangle(label, 6, size - 10, size - 12, 6);
            }
            return bmp;
        }

        public static Bitmap CreateCancelDocIcon(int size = 24)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            {
                using (var pen = new Pen(Color.FromArgb(217, 119, 6), 2.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    g.DrawArc(pen, 5, 6, size - 10, size - 10, 180, 240);
                    g.DrawLine(pen, 5, 11, 2, 7);
                    g.DrawLine(pen, 5, 11, 9, 8);
                }
            }
            return bmp;
        }

        public static Bitmap CreateDeleteDocIcon(int size = 24)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            {
                using (var lidPen = new Pen(Color.FromArgb(185, 28, 28), 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    g.DrawLine(lidPen, 4, 6, size - 4, 6);
                    g.DrawLine(lidPen, 9, 3, size - 9, 3);
                }
                using (var binFill = new SolidBrush(Color.FromArgb(254, 226, 226)))
                    g.FillRectangle(binFill, 6, 7, size - 12, size - 10);
                using (var binPen = new Pen(Color.FromArgb(185, 28, 28), 1.5f))
                    g.DrawRectangle(binPen, 6, 7, size - 12, size - 10);
                using (var rib = new Pen(Color.FromArgb(220, 38, 38), 1.3f))
                {
                    g.DrawLine(rib, 10, 10, 10, size - 6);
                    g.DrawLine(rib, size - 10, 10, size - 10, size - 6);
                }
            }
            return bmp;
        }

        public static Bitmap CreatePrintDocIcon(int size = 24)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            {
                using (var paper = new SolidBrush(Color.White))
                    g.FillRectangle(paper, 6, 3, size - 12, 6);
                using (var body = new SolidBrush(Color.FromArgb(51, 65, 85)))
                    g.FillRectangle(body, 3, 8, size - 6, 8);
                using (var outPaper = new SolidBrush(Color.White))
                    g.FillRectangle(outPaper, 6, 14, size - 12, 7);
                using (var border = new Pen(Color.FromArgb(30, 41, 59), 1.2f))
                {
                    g.DrawRectangle(border, 6, 3, size - 12, 5);
                    g.DrawRectangle(border, 6, 14, size - 12, 7);
                }
            }
            return bmp;
        }

        public static Bitmap CreateNavFirstIcon(int size = 22)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            using (var b = new SolidBrush(Color.FromArgb(26, 58, 95)))
            {
                g.FillRectangle(b, size - 6, 5, 2.5f, size - 10);
                g.FillPolygon(b, new[] { new PointF(size - 8, 5), new PointF(size - 8, size - 5), new PointF(5, size * 0.5f) });
            }
            return bmp;
        }

        public static Bitmap CreateNavPrevIcon(int size = 22)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            using (var b = new SolidBrush(Color.FromArgb(26, 58, 95)))
            {
                g.FillPolygon(b, new[] { new PointF(size - 6, 5), new PointF(size - 6, size - 5), new PointF(6, size * 0.5f) });
            }
            return bmp;
        }

        public static Bitmap CreateNavNextIcon(int size = 22)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            using (var b = new SolidBrush(Color.FromArgb(26, 58, 95)))
            {
                g.FillPolygon(b, new[] { new PointF(6, 5), new PointF(6, size - 5), new PointF(size - 6, size * 0.5f) });
            }
            return bmp;
        }

        public static Bitmap CreateNavLastIcon(int size = 22)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            using (var b = new SolidBrush(Color.FromArgb(26, 58, 95)))
            {
                g.FillRectangle(b, 3.5f, 5, 2.5f, size - 10);
                g.FillPolygon(b, new[] { new PointF(8, 5), new PointF(8, size - 5), new PointF(size - 5, size * 0.5f) });
            }
            return bmp;
        }

        public static Bitmap CreateQuickNavIcon(int size = 24)
        {
            var bmp = new Bitmap(size, size);
            using (var g = CreateHighQualityGraphics(bmp))
            {
                using (var b = new SolidBrush(Color.FromArgb(37, 99, 235)))
                {
                    g.FillRectangle(b, 3, 3, 8, 8);
                    g.FillRectangle(b, size - 11, 3, 8, 8);
                    g.FillRectangle(b, 3, size - 11, 8, 8);
                }
                using (var teal = new SolidBrush(Color.FromArgb(13, 148, 136)))
                    g.FillRectangle(teal, size - 11, size - 11, 8, 8);
            }
            return bmp;
        }

        public static Bitmap CreateCloseDocIcon(int size = 24) => CreateExitIcon(size);
    }
}
