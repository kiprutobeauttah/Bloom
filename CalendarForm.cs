using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.IO;
using System.Runtime.InteropServices;
using PdfSharp.Pdf;
using PdfSharp.Drawing;

namespace Bloom
{
    public partial class CalendarForm : Form
    {
        private int currentYear = DateTime.Now.Year;
        private Color headerColor = Color.FromArgb(41, 128, 185);
        private Color weekendColor = Color.FromArgb(255, 192, 203);
        private Color weekdayColor = Color.White;
        private Color borderColor = Color.FromArgb(52, 73, 94);
        private int borderWidth = 2;
        private string selectedPattern = "None";
        private Image backgroundImage = null;
        private Font calendarFont = new Font("Segoe UI", 9F, FontStyle.Bold);
        private string userName = "";
        private string namePosition = "Bottom";
        private Font nameFont = new Font("Segoe UI", 16F, FontStyle.Bold);
        private int gridColumns = 4;
        private int gridRows = 3;
        private int monthPadding = 15;
        private string backgroundCover = "Stretch";
        private int startYear = DateTime.Now.Year;
        private int endYear = DateTime.Now.Year;
        private Color outerBorderColor = Color.FromArgb(44, 62, 80);
        private int outerBorderWidth = 5;
        private string sideNotes = "";
        private string sideNotesPosition = "Right";
        private Font sideNotesFont = new Font("Segoe UI", 10F, FontStyle.Regular);

        public CalendarForm()
        {
            InitializeComponent();
            InitializeCustomizations();
            DrawYearCalendar();
        }

        private void InitializeCustomizations()
        {
            numYear.Value = currentYear;
            cmbPattern.SelectedIndex = 0;
            cmbBorderStyle.SelectedIndex = 0;
            trackBorderWidth.Value = 2;
            lblBorderWidth.Text = "2px";
            cmbNamePosition.SelectedIndex = 0;
            numColumns.Value = 4;
            numRows.Value = 3;
            trackPadding.Value = 15;
            lblPaddingValue.Text = "15px";
            cmbBackgroundCover.SelectedIndex = 0;
            numStartYear.Value = currentYear;
            numEndYear.Value = currentYear;
            trackOuterBorder.Value = 5;
            lblOuterBorderValue.Text = "5px";
            cmbSideNotesPosition.SelectedIndex = 0;
        }

        private void DrawYearCalendar()
        {
            panelCalendar.Controls.Clear();
            
            // Set background image for entire panel if available
            if (backgroundImage != null)
            {
                panelCalendar.BackgroundImage = backgroundImage;
                SetBackgroundImageLayout();
            }
            else
            {
                panelCalendar.BackgroundImage = null;
            }
            
            int monthWidth = 280;
            int monthHeight = 220;
            
            // Calculate available space for name
            int nameSpace = 0;
            if (!string.IsNullOrEmpty(userName))
            {
                nameSpace = (namePosition == "Left" || namePosition == "Right") ? 150 : 80;
            }
            
            // Calculate total years to display
            int totalYears = endYear - startYear + 1;
            int monthsToDisplay = totalYears * 12;
            
            for (int i = 0; i < monthsToDisplay; i++)
            {
                int yearOffset = i / 12;
                int month = (i % 12) + 1;
                int displayYear = startYear + yearOffset;
                
                Panel monthPanel = CreateMonthPanel(month, displayYear, monthWidth, monthHeight);
                
                int row = i / gridColumns;
                int col = i % gridColumns;
                
                int xOffset = (namePosition == "Left") ? nameSpace : 0;
                int yOffset = (namePosition == "Top") ? nameSpace : 0;
                
                monthPanel.Location = new Point(
                    outerBorderWidth + monthPadding + col * (monthWidth + monthPadding) + xOffset,
                    outerBorderWidth + monthPadding + row * (monthHeight + monthPadding) + yOffset
                );
                
                panelCalendar.Controls.Add(monthPanel);
            }
            
            // Draw outer border
            DrawOuterBorder();
            
            // Draw name if provided
            if (!string.IsNullOrEmpty(userName))
            {
                DrawUserName();
            }
            
            // Draw side notes if provided
            if (!string.IsNullOrEmpty(sideNotes))
            {
                DrawSideNotes();
            }
        }

        private void DrawSideNotes()
        {
            Panel notesPanel = new Panel
            {
                BackColor = Color.FromArgb(250, 250, 250),
                BorderStyle = BorderStyle.FixedSingle
            };
            
            TextBox notesTextBox = new TextBox
            {
                Text = sideNotes,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(250, 250, 250),
                ForeColor = Color.FromArgb(44, 62, 80),
                Font = sideNotesFont,
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };
            
            Label titleLabel = new Label
            {
                Text = "📝 Notes & Goals",
                Font = new Font(sideNotesFont.FontFamily, 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(41, 128, 185),
                BackColor = Color.FromArgb(240, 240, 240),
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            notesPanel.Controls.Add(notesTextBox);
            notesPanel.Controls.Add(titleLabel);
            
            int totalWidth = gridColumns * 280 + (gridColumns - 1) * monthPadding;
            int totalHeight = gridRows * 220 + (gridRows - 1) * monthPadding;
            int notesWidth = 250;
            
            switch (sideNotesPosition)
            {
                case "Right":
                    notesPanel.Size = new Size(notesWidth, totalHeight);
                    notesPanel.Location = new Point(outerBorderWidth + monthPadding + totalWidth + monthPadding, outerBorderWidth + monthPadding);
                    break;
                case "Left":
                    notesPanel.Size = new Size(notesWidth, totalHeight);
                    notesPanel.Location = new Point(outerBorderWidth + monthPadding, outerBorderWidth + monthPadding);
                    
                    // Shift calendar to the right
                    foreach (Control ctrl in panelCalendar.Controls)
                    {
                        if (ctrl is Panel && ctrl != notesPanel)
                        {
                            ctrl.Location = new Point(ctrl.Location.X + notesWidth + monthPadding, ctrl.Location.Y);
                        }
                    }
                    break;
                case "Bottom":
                    notesPanel.Size = new Size(totalWidth, 150);
                    notesPanel.Location = new Point(outerBorderWidth + monthPadding, outerBorderWidth + monthPadding + totalHeight + monthPadding);
                    break;
            }
            
            panelCalendar.Controls.Add(notesPanel);
        }

        private void SetBackgroundImageLayout()
        {
            switch (backgroundCover)
            {
                case "Stretch":
                    panelCalendar.BackgroundImageLayout = ImageLayout.Stretch;
                    break;
                case "Fit":
                    panelCalendar.BackgroundImageLayout = ImageLayout.Zoom;
                    break;
                case "Fill":
                    panelCalendar.BackgroundImageLayout = ImageLayout.Stretch;
                    break;
                case "Tile":
                    panelCalendar.BackgroundImageLayout = ImageLayout.Tile;
                    break;
                default:
                    panelCalendar.BackgroundImageLayout = ImageLayout.Stretch;
                    break;
            }
        }
        
        private void DrawOuterBorder()
        {
            if (outerBorderWidth > 0)
            {
                Panel borderPanel = new Panel
                {
                    BackColor = outerBorderColor,
                    Location = new Point(0, 0),
                    Size = new Size(outerBorderWidth, panelCalendar.Height)
                };
                panelCalendar.Controls.Add(borderPanel);
                
                borderPanel = new Panel
                {
                    BackColor = outerBorderColor,
                    Location = new Point(0, 0),
                    Size = new Size(panelCalendar.Width, outerBorderWidth)
                };
                panelCalendar.Controls.Add(borderPanel);
            }
        }
        
        private void DrawUserName()
        {
            Label nameLabel = new Label
            {
                Text = userName,
                Font = nameFont,
                ForeColor = headerColor,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            int totalWidth = gridColumns * 280 + (gridColumns - 1) * 15;
            int totalHeight = gridRows * 220 + (gridRows - 1) * 15;
            
            switch (namePosition)
            {
                case "Top":
                    nameLabel.Size = new Size(totalWidth, 60);
                    nameLabel.Location = new Point(15, 15);
                    break;
                case "Bottom":
                    nameLabel.Size = new Size(totalWidth, 60);
                    nameLabel.Location = new Point(15, 15 + totalHeight + 15);
                    break;
                case "Left":
                    nameLabel.Size = new Size(130, totalHeight);
                    nameLabel.Location = new Point(15, 15);
                    nameLabel.TextAlign = ContentAlignment.MiddleCenter;
                    break;
                case "Right":
                    nameLabel.Size = new Size(130, totalHeight);
                    nameLabel.Location = new Point(15 + totalWidth + 15, 15);
                    nameLabel.TextAlign = ContentAlignment.MiddleCenter;
                    break;
            }
            
            panelCalendar.Controls.Add(nameLabel);
        }

        private Panel CreateMonthPanel(int month, int year, int width, int height)
        {
            Panel panel = new Panel
            {
                Size = new Size(width, height),
                BackColor = weekdayColor,
                BorderStyle = BorderStyle.None
            };
            
            panel.Paint += (s, e) => DrawMonthContent(e.Graphics, month, year, width, height);
            
            return panel;
        }

        private void DrawMonthContent(Graphics g, int month, int year, int width, int height)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            
            // Draw background pattern (not image - image is on panel background)
            DrawPattern(g, width, height);
            
            // Draw border
            DrawBorder(g, width, height);
            
            // Draw month header
            Rectangle headerRect = new Rectangle(0, 0, width, 35);
            using (SolidBrush headerBrush = new SolidBrush(headerColor))
            {
                g.FillRectangle(headerBrush, headerRect);
            }
            
            string monthName = new DateTime(year, month, 1).ToString("MMMM yyyy");
            using (Font headerFont = new Font("Segoe UI", 12F, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.White))
            {
                StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(monthName, headerFont, textBrush, headerRect, sf);
            }
            
            // Draw day headers
            string[] dayNames = { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
            int cellWidth = width / 7;
            int yPos = 40;
            
            for (int i = 0; i < 7; i++)
            {
                Rectangle dayHeaderRect = new Rectangle(i * cellWidth, yPos, cellWidth, 25);
                using (SolidBrush dayBrush = new SolidBrush(Color.FromArgb(236, 240, 241)))
                {
                    g.FillRectangle(dayBrush, dayHeaderRect);
                }
                
                using (Font dayFont = new Font("Segoe UI", 8F, FontStyle.Bold))
                using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(52, 73, 94)))
                {
                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(dayNames[i], dayFont, textBrush, dayHeaderRect, sf);
                }
            }
            
            // Draw calendar days
            DateTime firstDay = new DateTime(year, month, 1);
            int daysInMonth = DateTime.DaysInMonth(year, month);
            int startDayOfWeek = (int)firstDay.DayOfWeek;
            
            yPos = 70;
            int cellHeight = (height - yPos - 5) / 6;
            
            int dayCounter = 1;
            for (int week = 0; week < 6; week++)
            {
                for (int day = 0; day < 7; day++)
                {
                    if ((week == 0 && day < startDayOfWeek) || dayCounter > daysInMonth)
                        continue;
                    
                    Rectangle cellRect = new Rectangle(day * cellWidth + 2, yPos + week * cellHeight + 2, cellWidth - 4, cellHeight - 4);
                    
                    // Color weekend days differently
                    Color cellColor = (day == 0 || day == 6) ? weekendColor : weekdayColor;
                    using (SolidBrush cellBrush = new SolidBrush(cellColor))
                    {
                        g.FillRectangle(cellBrush, cellRect);
                    }
                    
                    // Highlight today
                    if (dayCounter == DateTime.Now.Day && month == DateTime.Now.Month && year == DateTime.Now.Year)
                    {
                        using (Pen todayPen = new Pen(Color.FromArgb(231, 76, 60), 2))
                        {
                            g.DrawRectangle(todayPen, cellRect);
                        }
                    }
                    
                    // Draw day number
                    using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(44, 62, 80)))
                    {
                        StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString(dayCounter.ToString(), calendarFont, textBrush, cellRect, sf);
                    }
                    
                    dayCounter++;
                }
            }
        }

        private void DrawPattern(Graphics g, int width, int height)
        {
            switch (selectedPattern)
            {
                case "Dots":
                    using (SolidBrush dotBrush = new SolidBrush(Color.FromArgb(30, headerColor)))
                    {
                        for (int x = 0; x < width; x += 20)
                            for (int y = 0; y < height; y += 20)
                                g.FillEllipse(dotBrush, x, y, 4, 4);
                    }
                    break;
                case "Stripes":
                    using (Pen stripePen = new Pen(Color.FromArgb(20, headerColor), 2))
                    {
                        for (int x = 0; x < width + height; x += 15)
                            g.DrawLine(stripePen, x, 0, x - height, height);
                    }
                    break;
                case "Grid":
                    using (Pen gridPen = new Pen(Color.FromArgb(15, headerColor), 1))
                    {
                        for (int x = 0; x < width; x += 20)
                            g.DrawLine(gridPen, x, 0, x, height);
                        for (int y = 0; y < height; y += 20)
                            g.DrawLine(gridPen, 0, y, width, y);
                    }
                    break;
                case "Gradient":
                    using (LinearGradientBrush gradBrush = new LinearGradientBrush(
                        new Rectangle(0, 0, width, height),
                        Color.FromArgb(30, headerColor),
                        Color.FromArgb(5, headerColor),
                        LinearGradientMode.Vertical))
                    {
                        g.FillRectangle(gradBrush, 0, 0, width, height);
                    }
                    break;
            }
        }

        private void DrawBorder(Graphics g, int width, int height)
        {
            using (Pen borderPen = new Pen(borderColor, borderWidth))
            {
                if (cmbBorderStyle.SelectedIndex == 1)
                    borderPen.DashStyle = DashStyle.Dash;
                else if (cmbBorderStyle.SelectedIndex == 2)
                    borderPen.DashStyle = DashStyle.Dot;
                
                g.DrawRectangle(borderPen, borderWidth / 2, borderWidth / 2, width - borderWidth, height - borderWidth);
            }
        }

        private void btnHeaderColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    headerColor = cd.Color;
                    btnHeaderColor.BackColor = headerColor;
                    DrawYearCalendar();
                }
            }
        }

        private void btnWeekendColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    weekendColor = cd.Color;
                    btnWeekendColor.BackColor = weekendColor;
                    DrawYearCalendar();
                }
            }
        }

        private void btnBorderColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    borderColor = cd.Color;
                    btnBorderColor.BackColor = borderColor;
                    DrawYearCalendar();
                }
            }
        }

        private void btnBackgroundImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    backgroundImage = Image.FromFile(ofd.FileName);
                    panelCalendar.BackgroundImage = backgroundImage;
                    SetBackgroundImageLayout();
                }
            }
        }

        private void btnClearBackground_Click(object sender, EventArgs e)
        {
            backgroundImage = null;
            panelCalendar.BackgroundImage = null;
        }

        private void cmbPattern_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedPattern = cmbPattern.SelectedItem.ToString();
            DrawYearCalendar();
        }

        private void cmbBorderStyle_SelectedIndexChanged(object sender, EventArgs e)
        {
            DrawYearCalendar();
        }

        private void trackBorderWidth_Scroll(object sender, EventArgs e)
        {
            borderWidth = trackBorderWidth.Value;
            lblBorderWidth.Text = $"{borderWidth}px";
            DrawYearCalendar();
        }

        private void numYear_ValueChanged(object sender, EventArgs e)
        {
            currentYear = (int)numYear.Value;
            DrawYearCalendar();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            userName = txtName.Text;
            DrawYearCalendar();
        }

        private void cmbNamePosition_SelectedIndexChanged(object sender, EventArgs e)
        {
            namePosition = cmbNamePosition.SelectedItem.ToString();
            DrawYearCalendar();
        }

        private void btnNameFont_Click(object sender, EventArgs e)
        {
            using (FontDialog fd = new FontDialog())
            {
                fd.Font = nameFont;
                if (fd.ShowDialog() == DialogResult.OK)
                {
                    nameFont = fd.Font;
                    DrawYearCalendar();
                }
            }
        }

        private void numColumns_ValueChanged(object sender, EventArgs e)
        {
            gridColumns = (int)numColumns.Value;
            gridRows = (int)Math.Ceiling(12.0 / gridColumns);
            numRows.Value = gridRows;
            DrawYearCalendar();
        }

        private void numRows_ValueChanged(object sender, EventArgs e)
        {
            gridRows = (int)numRows.Value;
            DrawYearCalendar();
        }

        private void trackPadding_Scroll(object sender, EventArgs e)
        {
            monthPadding = trackPadding.Value;
            lblPaddingValue.Text = $"{monthPadding}px";
            DrawYearCalendar();
        }

        private void cmbBackgroundCover_SelectedIndexChanged(object sender, EventArgs e)
        {
            backgroundCover = cmbBackgroundCover.SelectedItem.ToString();
            if (backgroundImage != null)
            {
                SetBackgroundImageLayout();
            }
        }

        private void numStartYear_ValueChanged(object sender, EventArgs e)
        {
            startYear = (int)numStartYear.Value;
            if (startYear > endYear)
            {
                endYear = startYear;
                numEndYear.Value = endYear;
            }
            DrawYearCalendar();
        }

        private void numEndYear_ValueChanged(object sender, EventArgs e)
        {
            endYear = (int)numEndYear.Value;
            if (endYear < startYear)
            {
                startYear = endYear;
                numStartYear.Value = startYear;
            }
            DrawYearCalendar();
        }

        private void btnOuterBorderColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    outerBorderColor = cd.Color;
                    btnOuterBorderColor.BackColor = outerBorderColor;
                    DrawYearCalendar();
                }
            }
        }

        private void trackOuterBorder_Scroll(object sender, EventArgs e)
        {
            outerBorderWidth = trackOuterBorder.Value;
            lblOuterBorderValue.Text = $"{outerBorderWidth}px";
            DrawYearCalendar();
        }

        private async void btnLoadWebImage_Click(object sender, EventArgs e)
        {
            string url = txtImageUrl.Text.Trim();
            
            if (string.IsNullOrEmpty(url))
            {
                // Use random Unsplash image
                url = "https://source.unsplash.com/1200x800/?nature,calendar";
            }
            
            try
            {
                btnLoadWebImage.Enabled = false;
                btnLoadWebImage.Text = "Loading...";
                
                using (System.Net.WebClient client = new System.Net.WebClient())
                {
                    byte[] imageData = await System.Threading.Tasks.Task.Run(() => client.DownloadData(url));
                    using (MemoryStream ms = new MemoryStream(imageData))
                    {
                        backgroundImage = Image.FromStream(ms);
                    }
                }
                
                panelCalendar.BackgroundImage = backgroundImage;
                SetBackgroundImageLayout();
                MessageBox.Show("Image loaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLoadWebImage.Enabled = true;
                btnLoadWebImage.Text = "Load from Web";
            }
        }

        private void txtSideNotes_TextChanged(object sender, EventArgs e)
        {
            sideNotes = txtSideNotes.Text;
            DrawYearCalendar();
        }

        private void cmbSideNotesPosition_SelectedIndexChanged(object sender, EventArgs e)
        {
            sideNotesPosition = cmbSideNotesPosition.SelectedItem.ToString();
            DrawYearCalendar();
        }

        private void btnSideNotesFont_Click(object sender, EventArgs e)
        {
            using (FontDialog fd = new FontDialog())
            {
                fd.Font = sideNotesFont;
                if (fd.ShowDialog() == DialogResult.OK)
                {
                    sideNotesFont = fd.Font;
                    DrawYearCalendar();
                }
            }
        }

        private void btnTips_Click(object sender, EventArgs e)
        {
            string tips = "📌 CALENDAR TIPS & TRICKS\n\n" +
                         "🎨 COLOR CUSTOMIZATION:\n" +
                         "• Click color buttons to open color picker\n" +
                         "• Try matching colors for a cohesive look\n" +
                         "• Use light colors for better readability\n\n" +
                         "🖼️ PATTERNS & BACKGROUNDS:\n" +
                         "• Patterns add subtle texture\n" +
                         "• Use transparent backgrounds for patterns\n" +
                         "• Background images work best at low opacity\n\n" +
                         "✏️ PERSONALIZATION:\n" +
                         "• Add your name for a personal touch\n" +
                         "• Try different fonts for unique styles\n" +
                         "• Position name where it looks best\n\n" +
                         "📐 LAYOUT:\n" +
                         "• 4x3 grid is standard (4 columns, 3 rows)\n" +
                         "• Try 3x4 for portrait orientation\n" +
                         "• 6x2 works great for wide displays\n\n" +
                         "💾 EXPORT:\n" +
                         "• PDF preserves all your customizations\n" +
                         "• Perfect for printing or sharing\n" +
                         "• High quality output guaranteed\n\n" +
                         "✨ PRO TIP: Experiment with different combinations!";
            
            MessageBox.Show(tips, "💡 Tips & Tricks", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF File|*.pdf";
                sfd.FileName = $"Calendar_{currentYear}.pdf";
                
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    ExportToPDF(sfd.FileName);
                    MessageBox.Show("Calendar exported successfully!", "Export Complete", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void ExportToPDF(string filePath)
        {
            PdfDocument document = new PdfDocument();
            document.Info.Title = $"Calendar {currentYear}";
            
            PdfPage page = document.AddPage();
            page.Width = XUnit.FromInch(11);
            page.Height = XUnit.FromInch(8.5);
            
            XGraphics gfx = XGraphics.FromPdfPage(page);
            
            Bitmap bmp = new Bitmap(panelCalendar.Width, panelCalendar.Height);
            panelCalendar.DrawToBitmap(bmp, new Rectangle(0, 0, panelCalendar.Width, panelCalendar.Height));
            
            using (MemoryStream ms = new MemoryStream())
            {
                bmp.Save(ms, ImageFormat.Png);
                ms.Position = 0;
                XImage img = XImage.FromStream(ms);
                gfx.DrawImage(img, 0, 0, page.Width, page.Height);
            }
            
            document.Save(filePath);
        }

        private void panelCalendar_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
