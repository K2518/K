using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace JavdanEtabs20Bridge
{
    public sealed class MainForm : Form
    {
        private readonly TextBox packagePath = new TextBox();
        private readonly TextBox outputPath = new TextBox();
        private readonly TextBox log = new TextBox();
        private readonly NumericUpDown colWidth = new NumericUpDown();
        private readonly NumericUpDown colDepth = new NumericUpDown();
        private readonly NumericUpDown beamWidth = new NumericUpDown();
        private readonly NumericUpDown beamDepth = new NumericUpDown();
        private readonly CheckBox allowBuild = new CheckBox();
        private Dictionary<string, object> package;

        public MainForm()
        {
            Text = "JAVDAN SAZEH | ETABS 20 Bridge";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(780, 650);
            Size = new Size(900, 720);
            Font = new Font("Segoe UI", 9F);
            BuildUi();
        }

        private void BuildUi()
        {
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 7 };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            var header = new Label { Text = "پل ارتباطی جاودان سازه با ETABS 20", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 16, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
            root.Controls.Add(header, 0, 0);

            root.Controls.Add(PathRow("بسته ورودی JSON از سایت جاودان", packagePath, "انتخاب فایل", ChoosePackage), 0, 1);
            root.Controls.Add(PathRow("مسیر ذخیره فایل واقعی EDB", outputPath, "انتخاب مسیر", ChooseOutput), 0, 2);

            var sections = new GroupBox { Text = "ابعاد مقاطع اولیه (متر) — صرفاً مقادیر پیش‌فرض قابل تغییر، نه طراحی‌شده", Dock = DockStyle.Fill, Padding = new Padding(10) };
            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 2 };
            for (int i = 0; i < 4; i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            AddNumeric(grid, "عرض ستون", colWidth, 0, 0, 0.4m);
            AddNumeric(grid, "عمق ستون", colDepth, 1, 0, 0.4m);
            AddNumeric(grid, "عرض تیر", beamWidth, 2, 0, 0.3m);
            AddNumeric(grid, "عمق تیر", beamDepth, 3, 0, 0.5m);
            sections.Controls.Add(grid);
            root.Controls.Add(sections, 0, 3);

            allowBuild.Text = "می‌دانم این نسخه فقط قاب شبکه‌ای مفهومی می‌سازد؛ دیوار، دال، بارگذاری و تحلیل/طراحی خودکار ندارد. ساخت مدل را تأیید می‌کنم.";
            allowBuild.Dock = DockStyle.Fill;
            root.Controls.Add(allowBuild, 0, 4);

            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            var load = new Button { Text = "بررسی بسته ورودی", Width = 150, Height = 32 };
            load.Click += (s, e) => LoadPackage();
            var build = new Button { Text = "ساخت مدل در ETABS 20", Width = 190, Height = 32 };
            build.Click += (s, e) => BuildModel();
            actions.Controls.Add(load);
            actions.Controls.Add(build);
            root.Controls.Add(actions, 0, 5);

            log.Multiline = true;
            log.ScrollBars = ScrollBars.Vertical;
            log.ReadOnly = true;
            log.Dock = DockStyle.Fill;
            log.Font = new Font("Consolas", 9F);
            root.Controls.Add(log, 0, 6);
            WriteLog("آماده. ابتدا بسته JSON را از ماژول ETABS سایت جاودان دانلود و انتخاب کنید.");
            WriteLog("این برنامه فقط روی ویندوزی اجرا می‌شود که ETABS 20 و CSI API آن نصب و ثبت شده باشد.");
        }

        private Control PathRow(string label, TextBox box, string buttonText, Action action)
        {
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2 };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            panel.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            panel.SetColumnSpan(panel.GetControlFromPosition(0, 0), 2);
            box.Dock = DockStyle.Fill;
            panel.Controls.Add(box, 0, 1);
            var button = new Button { Text = buttonText, Dock = DockStyle.Fill };
            button.Click += (s, e) => action();
            panel.Controls.Add(button, 1, 1);
            return panel;
        }

        private void AddNumeric(TableLayoutPanel panel, string label, NumericUpDown input, int col, int row, decimal value)
        {
            var cell = new Panel { Dock = DockStyle.Fill };
            var l = new Label { Text = label, Dock = DockStyle.Top, Height = 22 };
            input.DecimalPlaces = 2; input.Minimum = 0.1m; input.Maximum = 5m; input.Increment = 0.05m; input.Value = value; input.Width = 110;
            input.Dock = DockStyle.Top;
            cell.Controls.Add(input); cell.Controls.Add(l); panel.Controls.Add(cell, col, row);
        }

        private void ChoosePackage()
        {
            using (var d = new OpenFileDialog { Filter = "JAVDAN ETABS package (*.json)|*.json|All files (*.*)|*.*" })
                if (d.ShowDialog(this) == DialogResult.OK) { packagePath.Text = d.FileName; LoadPackage(); }
        }

        private void ChooseOutput()
        {
            using (var d = new SaveFileDialog { Filter = "ETABS Model (*.edb)|*.edb", FileName = "JAVDAN-Structural-Model.edb" })
                if (d.ShowDialog(this) == DialogResult.OK) outputPath.Text = d.FileName;
        }

        private void LoadPackage()
        {
            try
            {
                if (!File.Exists(packagePath.Text)) throw new Exception("فایل JSON انتخاب نشده یا وجود ندارد.");
                var serializer = new JavaScriptSerializer { MaxJsonLength = 20 * 1024 * 1024 };
                package = serializer.Deserialize<Dictionary<string, object>>(File.ReadAllText(packagePath.Text));
                if (package == null || !package.ContainsKey("schema") || Convert.ToString(package["schema"]) != "javdan-etabs-input-package-v1")
                    throw new Exception("ساختار بسته ورودی جاودان معتبر نیست.");
                var project = package.ContainsKey("project") ? package["project"] as Dictionary<string, object> : null;
                var draft = package.ContainsKey("modelDraft") ? package["modelDraft"] as Dictionary<string, object> : null;
                if (draft == null) throw new Exception("modelDraft در بسته وجود ندارد. اطلاعات پروژه و شبکه محورها را در سایت تکمیل کنید.");
                WriteLog("بسته معتبر است: " + (project != null && project.ContainsKey("name") ? Convert.ToString(project["name"]) : "بدون نام"));
                WriteLog("پیش‌نویس مدل: " + GetString(draft, "title", "بدون عنوان") + " | طبقات: " + GetInt(draft, "stories", 0) +
                    " | دهانه X: " + GetInt(draft, "gridX", 0) + " | دهانه Y: " + GetInt(draft, "gridY", 0));
                WriteLog("توجه: این بسته به‌تنهایی هندسه نقشه معماری را استخراج نمی‌کند؛ داده‌های شبکه باید توسط مهندس تأیید شوند.");
            }
            catch (Exception ex) { package = null; WriteLog("خطا در بررسی بسته: " + ex.Message); }
        }

        private void BuildModel()
        {
            try
            {
                if (package == null) LoadPackage();
                if (package == null) return;
                if (!allowBuild.Checked) throw new Exception("ابتدا محدودیت‌ها را مطالعه و ساخت مدل مفهومی را تأیید کنید.");
                if (string.IsNullOrWhiteSpace(outputPath.Text)) ChooseOutput();
                if (string.IsNullOrWhiteSpace(outputPath.Text)) return;

                var draft = package["modelDraft"] as Dictionary<string, object>;
                int stories = GetInt(draft, "stories", 0);
                int baysX = GetInt(draft, "gridX", 0);
                int baysY = GetInt(draft, "gridY", 0);
                double height = GetDouble(draft, "typicalStoryHeight", 0);
                if (stories < 1 || stories > 60 || baysX < 1 || baysX > 20 || baysY < 1 || baysY > 20 || height <= 0 || height > 10)
                    throw new Exception("تعداد طبقات، دهانه‌ها یا ارتفاع طبقه نامعتبر است.");

                var bx = GetDoubleArray(draft, "bayWidths", baysX, 5.0);
                var by = GetDoubleArray(draft, "bayLengths", baysY, 4.0);
                var xs = Cumulative(bx);
                var ys = Cumulative(by);

                var etabsType = Type.GetTypeFromProgID("CSI.ETABS.API.ETABSObject");
                if (etabsType == null) throw new Exception("COM API مربوط به ETABS ثبت نشده است. ETABS 20 را Repair کنید و برنامه را با همان سطح دسترسی اجرا کنید.");
                dynamic etabs = Activator.CreateInstance(etabsType);
                int ret = etabs.ApplicationStart();
                Check(ret, "ApplicationStart");
                dynamic sap = etabs.SapModel;
                Check((int)sap.InitializeNewModel(6), "InitializeNewModel(kN_m_C)");
                Check((int)sap.File.NewBlank(), "NewBlank");

                const string mat = "JAVDAN_C30_DEMO";
                Check((int)sap.PropMaterial.SetMaterial(mat, 2), "SetMaterial");
                double fc = GetConcreteFc();
                double e = 4700.0 * Math.Sqrt(fc) * 1000.0;
                Check((int)sap.PropMaterial.SetMPIsotropic(mat, e, 0.2, 0.00001), "SetMPIsotropic");
                Check((int)sap.PropFrame.SetRectangle("JAVDAN_COL_DEMO", mat, (double)colDepth.Value, (double)colWidth.Value), "SetRectangle column");
                Check((int)sap.PropFrame.SetRectangle("JAVDAN_BEAM_DEMO", mat, (double)beamDepth.Value, (double)beamWidth.Value), "SetRectangle beam");

                var supports = new HashSet<string>();
                foreach (double x in xs)
                foreach (double y in ys)
                {
                    string point = "";
                    Check((int)sap.PointObj.AddCartesian(x, y, 0.0, ref point), "AddCartesian support point");
                    bool[] restraint = new bool[] { true, true, true, true, true, true };
                    Check((int)sap.PointObj.SetRestraint(point, restraint), "SetRestraint");
                    supports.Add(point);
                }

                int columns = 0, beams = 0;
                for (int level = 0; level < stories; level++)
                {
                    double z0 = level * height, z1 = (level + 1) * height;
                    foreach (double x in xs)
                    foreach (double y in ys)
                    {
                        string name = "";
                        Check((int)sap.FrameObj.AddByCoord(x, y, z0, x, y, z1, ref name, "JAVDAN_COL_DEMO", "Global", 0), "AddByCoord column");
                        columns++;
                    }
                    foreach (double z in new double[] { z1 })
                    {
                        for (int yi = 0; yi < ys.Length; yi++)
                            for (int xi = 0; xi < xs.Length - 1; xi++)
                            {
                                string name = "";
                                Check((int)sap.FrameObj.AddByCoord(xs[xi], ys[yi], z, xs[xi + 1], ys[yi], z, ref name, "JAVDAN_BEAM_DEMO", "Global", 0), "AddByCoord beam X");
                                beams++;
                            }
                        for (int xi = 0; xi < xs.Length; xi++)
                            for (int yi = 0; yi < ys.Length - 1; yi++)
                            {
                                string name = "";
                                Check((int)sap.FrameObj.AddByCoord(xs[xi], ys[yi], z, xs[xi], ys[yi + 1], z, ref name, "JAVDAN_BEAM_DEMO", "Global", 0), "AddByCoord beam Y");
                                beams++;
                            }
                    }
                }

                string folder = Path.GetDirectoryName(outputPath.Text);
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                Check((int)sap.File.Save(outputPath.Text), "File.Save");
                try { sap.View.RefreshView(0, false); } catch { }
                WriteLog("ساخت مدل در ETABS انجام شد و فایل ذخیره شد: " + outputPath.Text);
                WriteLog("اعضای ایجادشده: " + columns + " ستون، " + beams + " تیر، " + supports.Count + " گره تکیه‌گاهی.");
                WriteLog("تحلیل اجرا نشده است. دال، دیوار برشی، بازشو، بارها، جرم، دیافراگم، ترکیب‌بار و تنظیمات طراحی باید جداگانه تکمیل شوند.");
                WriteLog("پیش از هر تحلیل یا استفاده اجرایی، مدل و تمام فرضیات باید توسط مهندس محاسب بررسی و اصلاح شوند.");
            }
            catch (Exception ex) { WriteLog("ساخت مدل متوقف شد: " + ex.Message); }
        }

        private double GetConcreteFc()
        {
            var inputs = package.ContainsKey("inputs") ? package["inputs"] as Dictionary<string, object> : null;
            double fc = inputs != null && inputs.ContainsKey("fc") ? ToDouble(inputs["fc"], 30) : 30;
            if (fc < 10 || fc > 100) throw new Exception("مقاومت فشاری بتن خارج از محدوده کنترل اولیه است.");
            return fc;
        }

        private static double[] GetDoubleArray(Dictionary<string, object> d, string key, int count, double fallback)
        {
            var arr = d.ContainsKey(key) ? d[key] as object[] : null;
            var result = new double[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = arr != null && i < arr.Length ? ToDouble(arr[i], fallback) : fallback;
                if (result[i] <= 0 || result[i] > 30) throw new Exception("ابعاد دهانه " + key + " نامعتبر است.");
            }
            return result;
        }

        private static double[] Cumulative(double[] bays)
        {
            var result = new double[bays.Length + 1];
            for (int i = 0; i < bays.Length; i++) result[i + 1] = result[i] + bays[i];
            return result;
        }

        private static int GetInt(Dictionary<string, object> d, string key, int fallback) => d.ContainsKey(key) ? (int)Math.Round(ToDouble(d[key], fallback)) : fallback;
        private static double GetDouble(Dictionary<string, object> d, string key, double fallback) => d.ContainsKey(key) ? ToDouble(d[key], fallback) : fallback;
        private static string GetString(Dictionary<string, object> d, string key, string fallback) => d.ContainsKey(key) ? Convert.ToString(d[key]) : fallback;
        private static double ToDouble(object value, double fallback) { double n; return double.TryParse(Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out n) ? n : fallback; }
        private static void Check(int code, string operation) { if (code != 0) throw new Exception(operation + " با کد خطای CSI API برابر " + code + " متوقف شد."); }
        private void WriteLog(string message) { if (log.InvokeRequired) { log.Invoke(new Action<string>(WriteLog), message); return; } log.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + message + Environment.NewLine); }
    }
}