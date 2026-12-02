using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Drawing;
using System.IO;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace JavdanEtabs20Bridge
{
    public sealed class MainForm : Form
    {
        private readonly TextBox cadPath = new TextBox();
        private readonly TextBox modelPath = new TextBox();
        private readonly TextBox packagePath = new TextBox();
        private readonly TextBox outputPath = new TextBox();
        private readonly TextBox log = new TextBox();
        private readonly NumericUpDown colWidth = new NumericUpDown();
        private readonly NumericUpDown colDepth = new NumericUpDown();
        private readonly NumericUpDown beamWidth = new NumericUpDown();
        private readonly NumericUpDown beamDepth = new NumericUpDown();
        private readonly NumericUpDown wallThickness = new NumericUpDown();
        private readonly NumericUpDown slabThickness = new NumericUpDown();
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
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 9 };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 142));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            var header = new Label { Text = "پل ارتباطی جاودان سازه با ETABS 20", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 16, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
            root.Controls.Add(header, 0, 0);

            root.Controls.Add(PathRow("نقشه معماری برای بازکردن در AutoCAD (DWG / DXF)", cadPath, "انتخاب نقشه", ChooseCad), 0, 1);
            root.Controls.Add(PathRow("مدل ETABS برای بازکردن در نرم‌افزار اصلی (EDB)", modelPath, "انتخاب مدل", ChooseModel), 0, 2);
            root.Controls.Add(PathRow("بسته ورودی JSON از سایت جاودان", packagePath, "انتخاب فایل", ChoosePackage), 0, 3);
            root.Controls.Add(PathRow("مسیر ذخیره فایل واقعی EDB", outputPath, "انتخاب مسیر", ChooseOutput), 0, 4);

            var sections = new GroupBox { Text = "ابعاد مقاطع اولیه (متر) — صرفاً مقادیر پیش‌فرض قابل تغییر، نه طراحی‌شده", Dock = DockStyle.Fill, Padding = new Padding(10) };
            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 6, RowCount = 1 };
            for (int i = 0; i < 6; i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66f));
            AddNumeric(grid, "عرض ستون", colWidth, 0, 0, 0.4m);
            AddNumeric(grid, "عمق ستون", colDepth, 1, 0, 0.4m);
            AddNumeric(grid, "عرض تیر", beamWidth, 2, 0, 0.3m);
            AddNumeric(grid, "عمق تیر", beamDepth, 3, 0, 0.5m);
            AddNumeric(grid, "ضخامت دیوار", wallThickness, 4, 0, 0.2m);
            AddNumeric(grid, "ضخامت سقف", slabThickness, 5, 0, 0.18m);
            sections.Controls.Add(grid);
            root.Controls.Add(sections, 0, 5);

            allowBuild.Text = "می‌دانم مدل از لایه‌های دسته‌بندی‌شده DXF ساخته می‌شود؛ مقاطع و ضخامت‌ها فرض اولیه‌اند و بارگذاری، تحلیل و طراحی خودکار انجام نمی‌شود. ساخت پیش‌نویس هندسی را تأیید می‌کنم.";
            allowBuild.Dock = DockStyle.Fill;
            root.Controls.Add(allowBuild, 0, 6);

            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            var load = new Button { Text = "بررسی بسته ورودی", Width = 150, Height = 32 };
            load.Click += (s, e) => LoadPackage();
            var build = new Button { Text = "ساخت مدل در ETABS 20", Width = 190, Height = 32 };
            build.Click += (s, e) => BuildModel();
            var openCad = new Button { Text = "بازکردن نقشه در AutoCAD", Width = 190, Height = 32 };
            openCad.Click += (s, e) => OpenNativeFile(cadPath.Text, "نقشه CAD");
            var openModel = new Button { Text = "بازکردن مدل در ETABS", Width = 170, Height = 32 };
            openModel.Click += (s, e) => OpenNativeFile(modelPath.Text, "مدل ETABS");
            var convertCad = new Button { Text = "تبدیل DXF به DWG با AutoCAD", Width = 220, Height = 32 };
            convertCad.Click += (s, e) => ConvertDxfToDwg();
            var convertToDxf = new Button { Text = "تبدیل DWG به DXF برای مدل‌سازی", Width = 240, Height = 32 };
            convertToDxf.Click += (s, e) => ConvertDwgToDxf();
            actions.Controls.Add(load);
            actions.Controls.Add(build);
            actions.Controls.Add(openCad);
            actions.Controls.Add(openModel);
            actions.Controls.Add(convertCad);
            actions.Controls.Add(convertToDxf);
            root.Controls.Add(actions, 0, 7);

            log.Multiline = true;
            log.ScrollBars = ScrollBars.Vertical;
            log.ReadOnly = true;
            log.Dock = DockStyle.Fill;
            log.Font = new Font("Consolas", 9F);
            root.Controls.Add(log, 0, 8);
            WriteLog("آماده. نقشه DWG/DXF را انتخاب و در AutoCAD باز کنید؛ فایل EDB را نیز در ETABS اصلی باز کنید.");
            WriteLog("برای ساخت EDB، بسته JSON را از ماژول ETABS سایت جاودان انتخاب کنید.");
            WriteLog("این برنامه روی ویندوز اجرا می‌شود. برای ساخت EDB، ETABS 20 و CSI API باید نصب و ثبت شده باشند.");
            WriteLog("برای هر نقشه، واحد CAD و نقش لایه‌ها را در سایت تعیین کنید؛ مبدأ مختصات طبقات باید یکسان باشد.");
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

        private void ChooseCad()
        {
            using (var d = new OpenFileDialog { Filter = "نقشه‌های CAD (*.dwg;*.dxf)|*.dwg;*.dxf|همه فایل‌ها (*.*)|*.*" })
                if (d.ShowDialog(this) == DialogResult.OK) cadPath.Text = d.FileName;
        }

        private void ConvertDxfToDwg()
        {
            object app = null, documents = null, document = null;
            try
            {
                if (string.IsNullOrWhiteSpace(cadPath.Text) || !File.Exists(cadPath.Text))
                    throw new Exception("ابتدا یک فایل DXF معتبر انتخاب کنید.");
                if (!string.Equals(Path.GetExtension(cadPath.Text), ".dxf", StringComparison.OrdinalIgnoreCase))
                    throw new Exception("این تبدیل فقط برای فایل DXF انجام می‌شود؛ فایل DWG را مستقیماً در AutoCAD ویرایش کنید.");

                string output;
                using (var d = new SaveFileDialog { Filter = "AutoCAD Drawing (*.dwg)|*.dwg", FileName = Path.GetFileNameWithoutExtension(cadPath.Text) + ".dwg", InitialDirectory = Path.GetDirectoryName(cadPath.Text) })
                {
                    if (d.ShowDialog(this) != DialogResult.OK) return;
                    output = d.FileName;
                }

                Type acadType = Type.GetTypeFromProgID("AutoCAD.Application");
                if (acadType == null)
                    throw new Exception("AutoCAD در ویندوز نصب یا COM آن ثبت نشده است. ابتدا AutoCAD دسکتاپ را نصب و یک‌بار اجرا کنید.");

                try { app = Marshal.GetActiveObject("AutoCAD.Application"); }
                catch { app = Activator.CreateInstance(acadType); }

                app.GetType().InvokeMember("Visible", System.Reflection.BindingFlags.SetProperty, null, app, new object[] { true });
                documents = app.GetType().InvokeMember("Documents", System.Reflection.BindingFlags.GetProperty, null, app, null);
                document = documents.GetType().InvokeMember("Open", System.Reflection.BindingFlags.InvokeMethod, null, documents, new object[] { cadPath.Text, false, Type.Missing });
                document.GetType().InvokeMember("SaveAs", System.Reflection.BindingFlags.InvokeMethod, null, document, new object[] { output, 0, Type.Missing });
                WriteLog("تبدیل با AutoCAD انجام شد: " + output);
                WriteLog("فایل خروجی DWG واقعی است؛ برای کنترل سازگاری و اجزای نقشه آن را در AutoCAD بازبینی کنید.");
                MessageBox.Show(this, "فایل DWG ذخیره شد:\\n" + output, "JAVDAN SAZEH", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                WriteLog("تبدیل DXF به DWG ناموفق بود: " + ex.Message);
                MessageBox.Show(this, ex.Message, "تبدیل DWG", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (document != null && Marshal.IsComObject(document)) Marshal.ReleaseComObject(document);
                if (documents != null && Marshal.IsComObject(documents)) Marshal.ReleaseComObject(documents);
                if (app != null && Marshal.IsComObject(app)) Marshal.ReleaseComObject(app);
            }
        }

        private void ConvertDwgToDxf()
        {
            object app = null, documents = null, document = null;
            try
            {
                if (string.IsNullOrWhiteSpace(cadPath.Text) || !File.Exists(cadPath.Text))
                    throw new Exception("ابتدا فایل DWG معتبر را انتخاب کنید.");
                if (!string.Equals(Path.GetExtension(cadPath.Text), ".dwg", StringComparison.OrdinalIgnoreCase))
                    throw new Exception("این تبدیل برای فایل DWG است؛ اگر فایل DXF دارید، آن را مستقیماً در سایت بارگذاری کنید.");

                string output;
                using (var d = new SaveFileDialog { Filter = "AutoCAD 2013 DXF (*.dxf)|*.dxf", FileName = Path.GetFileNameWithoutExtension(cadPath.Text) + ".dxf", InitialDirectory = Path.GetDirectoryName(cadPath.Text) })
                {
                    if (d.ShowDialog(this) != DialogResult.OK) return;
                    output = d.FileName;
                }

                Type acadType = Type.GetTypeFromProgID("AutoCAD.Application");
                if (acadType == null)
                    throw new Exception("AutoCAD در ویندوز نصب یا COM آن ثبت نشده است. ابتدا AutoCAD دسکتاپ را نصب و یک‌بار اجرا کنید.");

                try { app = Marshal.GetActiveObject("AutoCAD.Application"); }
                catch { app = Activator.CreateInstance(acadType); }

                app.GetType().InvokeMember("Visible", System.Reflection.BindingFlags.SetProperty, null, app, new object[] { true });
                documents = app.GetType().InvokeMember("Documents", System.Reflection.BindingFlags.GetProperty, null, app, null);
                document = documents.GetType().InvokeMember("Open", System.Reflection.BindingFlags.InvokeMethod, null, documents, new object[] { cadPath.Text, false, Type.Missing });
                // AutoCAD ActiveX AcSaveAsType.ac2013_dxf = 61.
                document.GetType().InvokeMember("SaveAs", System.Reflection.BindingFlags.InvokeMethod, null, document, new object[] { output, 61, Type.Missing });

                if (!File.Exists(output) || new FileInfo(output).Length < 1024)
                    throw new Exception("AutoCAD فایل DXF معتبری تولید نکرد؛ خروجی پیدا نشد یا خالی است.");

                WriteLog("تبدیل DWG به DXF با AutoCAD انجام شد: " + output);
                WriteLog("DXF نسخه 2013 ذخیره شد؛ اکنون آن را در سایت جاودان در بخش نقشه‌های معماری/مدل‌سازی بارگذاری کنید.");
                MessageBox.Show(this, "فایل DXF آماده شد:\\n" + output + "\\n\\nاکنون فایل DXF را در سایت جاودان بارگذاری کنید.", "JAVDAN SAZEH", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                WriteLog("تبدیل DWG به DXF ناموفق بود: " + ex.Message);
                MessageBox.Show(this, ex.Message, "تبدیل DWG به DXF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (document != null && Marshal.IsComObject(document)) Marshal.ReleaseComObject(document);
                if (documents != null && Marshal.IsComObject(documents)) Marshal.ReleaseComObject(documents);
                if (app != null && Marshal.IsComObject(app)) Marshal.ReleaseComObject(app);
            }
        }

        private void ChooseModel()
        {
            using (var d = new OpenFileDialog { Filter = "ETABS Model (*.edb)|*.edb|All files (*.*)|*.*" })
                if (d.ShowDialog(this) == DialogResult.OK) modelPath.Text = d.FileName;
        }

        private void OpenNativeFile(string path, string kind)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) throw new Exception("ابتدا فایل معتبر را انتخاب کنید.");
                Process.Start(new ProcessStartInfo { FileName = path, UseShellExecute = true });
                WriteLog("درخواست بازکردن " + kind + " به ویندوز سپرده شد: " + path);
                WriteLog("اگر نرم‌افزار اصلی باز نشد، association فایل در ویندوز تنظیم یا نرم‌افزار از مسیر نصب اجرا شود.");
            }
            catch (Exception ex) { WriteLog("بازکردن " + kind + " ناموفق بود: " + ex.Message); MessageBox.Show(this, ex.Message, "JAVDAN", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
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
                var serializer = new JavaScriptSerializer { MaxJsonLength = 100 * 1024 * 1024 };
                package = serializer.Deserialize<Dictionary<string, object>>(File.ReadAllText(packagePath.Text));
                if (package == null || !package.ContainsKey("schema") || Convert.ToString(package["schema"]) != "javdan-etabs-input-package-v1")
                    throw new Exception("ساختار بسته ورودی جاودان معتبر نیست.");
                var project = Dict(package.ContainsKey("project") ? package["project"] : null);
                var draft = Dict(package.ContainsKey("modelDraft") ? package["modelDraft"] : null);
                if (draft == null) throw new Exception("modelDraft در بسته وجود ندارد.");
                var active = List(package.ContainsKey("activePlanPaths") ? package["activePlanPaths"] : null);
                var geometries = Dict(package.ContainsKey("planGeometries") ? package["planGeometries"] : null);
                if (active.Count == 0 || geometries == null) throw new Exception("هیچ پلان DXF فعالی در بسته نیست. در سایت پلان‌های طبقات را انتخاب و بسته JSON را دوباره دانلود کنید.");
                int usable = 0;
                foreach (object p in active) if (geometries.ContainsKey(Convert.ToString(p))) usable++;
                if (usable == 0) throw new Exception("هندسه نقشه‌های انتخاب‌شده داخل بسته موجود نیست؛ نقشه‌ها را در سایت بازخوانی و بسته جدید صادر کنید.");
                WriteLog("بسته معتبر است: " + GetString(project, "name", "بدون نام"));
                WriteLog("نقشه‌های فعال دارای هندسه: " + usable + " | واحد نقشه: " + GetString(package, "planUnits", "m"));
                WriteLog("هندسه بر اساس نقش لایه‌های ثبت‌شده در سایت ساخته می‌شود؛ هر لایه نامشخص باید قبل از خروجی دسته‌بندی شود.");
            }
            catch (Exception ex) { package = null; WriteLog("خطا در بررسی بسته: " + ex.Message); }
        }

        private void BuildModel()
        {
            try
            {
                if (package == null) LoadPackage();
                if (package == null) return;
                if (!allowBuild.Checked) throw new Exception("ابتدا محدودیت‌ها را مطالعه و ساخت پیش‌نویس هندسی را تأیید کنید.");
                if (string.IsNullOrWhiteSpace(outputPath.Text)) ChooseOutput();
                if (string.IsNullOrWhiteSpace(outputPath.Text)) return;

                var draft = Dict(package["modelDraft"]);
                int stories = GetInt(draft, "stories", 0);
                double height = GetDouble(draft, "typicalStoryHeight", 0);
                if (stories < 1 || stories > 60 || height <= 0 || height > 10) throw new Exception("تعداد طبقات یا ارتفاع طبقه نامعتبر است.");
                double scale = UnitScale(GetString(package, "planUnits", "m"));
                var active = List(package["activePlanPaths"]);
                var files = List(package.ContainsKey("planFiles") ? package["planFiles"] : null);
                var geometries = Dict(package["planGeometries"]);
                var allRoles = Dict(package.ContainsKey("planLayerRoles") ? package["planLayerRoles"] : null);
                var fileByPath = new Dictionary<string, Dictionary<string, object>>();
                foreach (object item in files) { var f = Dict(item); if (f != null && f.ContainsKey("path")) fileByPath[Convert.ToString(f["path"])] = f; }
                foreach (object pathObject in active)
                {
                    string activePath = Convert.ToString(pathObject);
                    if (string.IsNullOrWhiteSpace(activePath) || !fileByPath.ContainsKey(activePath))
                        throw new Exception("یکی از نقشه‌های فعال در فهرست فایل‌ها وجود ندارد: " + activePath);
                    if (!geometries.ContainsKey(activePath))
                        throw new Exception("هندسه یکی از نقشه‌های فعال در بسته موجود نیست: " + activePath + "؛ نقشه را دوباره به مدل اضافه و بسته را مجدداً صادر کنید.");
                }

                var planSegments = new List<PlanSegment>();
                double minX = double.MaxValue, minY = double.MaxValue;
                foreach (object pathObject in active)
                {
                    string path = Convert.ToString(pathObject);
                    if (!geometries.ContainsKey(path) || !fileByPath.ContainsKey(path)) continue;
                    var file = fileByPath[path];
                    double fileScale = scale * GetDouble(file, "drawingScale", 1.0);
                    if (double.IsNaN(fileScale) || fileScale <= 0 || fileScale > 1000)
                        throw new Exception("ضریب مقیاس ترسیم در فایل «" + GetString(file, "name", path) + "» نامعتبر است.");
                    string role = GetString(file, "role", "floor");
                    if (role == "site") continue;
                    int floor = role == "roof" ? stories : GetInt(file, "floor", 1);
                    if (role != "roof" && (floor < 1 || floor > stories))
                        throw new Exception("شماره طبقه نقشه «" + GetString(file, "name", path) + "» خارج از محدوده تعداد طبقات مدل است: " + floor);
                    var geo = Dict(geometries[path]);
                    if (geo == null) throw new Exception("ساختار هندسه نقشه نامعتبر است: " + GetString(file, "name", path));
                    var segs = List(geo.ContainsKey("segments") ? geo["segments"] : null);
                    var layers = List(geo.ContainsKey("segmentLayers") ? geo["segmentLayers"] : null);
                    var roleMap = Dict(allRoles != null && allRoles.ContainsKey(path) ? allRoles[path] : null);
                    var region = Dict(file.ContainsKey("modelRegion") ? file["modelRegion"] : null);
                    bool cropEnabled = region != null && region.ContainsKey("enabled") && Convert.ToBoolean(region["enabled"]);
                    double rMinX = 0, rMinY = 0, rMaxX = 0, rMaxY = 0;
                    if (cropEnabled)
                    {
                        rMinX = GetDouble(region, "minX", double.NaN); rMinY = GetDouble(region, "minY", double.NaN);
                        rMaxX = GetDouble(region, "maxX", double.NaN); rMaxY = GetDouble(region, "maxY", double.NaN);
                        if (double.IsNaN(rMinX) || double.IsNaN(rMinY) || double.IsNaN(rMaxX) || double.IsNaN(rMaxY) || rMaxX <= rMinX || rMaxY <= rMinY)
                            throw new Exception("محدوده برش نقشه «" + GetString(file, "name", path) + "» معتبر نیست؛ حداقل/حداکثر X و Y را کنترل کنید.");
                    }
                    for (int i = 0; i < segs.Count; i++)
                    {
                        var pair = List(segs[i]); if (pair.Count < 2) continue;
                        var a = Point(pair[0]); var b = Point(pair[1]); if (a == null || b == null) continue;
                        string layer = i < layers.Count ? Convert.ToString(layers[i]) : "0";
                        string layerRole = roleMap != null && roleMap.ContainsKey(layer) ? Convert.ToString(roleMap[layer]) : AutoRole(layer);
                        if (layerRole == "auto") layerRole = AutoRole(layer);
                        if (layerRole == "ignore" || layerRole == "opening" || layerRole == "stair") continue;
                        if (cropEnabled)
                        {
                            double x1 = a[0], y1 = a[1], x2 = b[0], y2 = b[1];
                            if (!ClipSegment(ref x1, ref y1, ref x2, ref y2, rMinX, rMinY, rMaxX, rMaxY)) continue;
                            a = new[] { x1, y1 }; b = new[] { x2, y2 };
                        }
                        var s = new PlanSegment { X1 = a[0] * fileScale, Y1 = a[1] * fileScale, X2 = b[0] * fileScale, Y2 = b[1] * fileScale, Layer = layer, Role = layerRole, Floor = floor, IsRoof = role == "roof" };
                        planSegments.Add(s);
                        minX = Math.Min(minX, Math.Min(s.X1, s.X2)); minY = Math.Min(minY, Math.Min(s.Y1, s.Y2));
                    }
                }
                if (planSegments.Count == 0) throw new Exception("هیچ خط سازه‌ای از لایه‌های انتخاب‌شده استخراج نشد. در سایت لایه‌های تیر، ستون، دیوار، دیوار برشی و سقف را دسته‌بندی کنید.");
                if (minX == double.MaxValue) throw new Exception("هندسه نقشه خالی است.");
                foreach (var s in planSegments) { s.X1 -= minX; s.X2 -= minX; s.Y1 -= minY; s.Y2 -= minY; }

                // Validate required engineering inputs before launching ETABS or creating a blank model.
                double fc = GetConcreteFc();
                var etabsType = Type.GetTypeFromProgID("CSI.ETABS.API.ETABSObject");
                if (etabsType == null) throw new Exception("COM API مربوط به ETABS ثبت نشده است. ETABS 20 را Repair کنید و برنامه را با همان سطح دسترسی اجرا کنید.");
                dynamic etabs = Activator.CreateInstance(etabsType);
                Check((int)etabs.ApplicationStart(), "ApplicationStart");
                dynamic sap = etabs.SapModel;
                Check((int)sap.InitializeNewModel(6), "InitializeNewModel(kN_m_C)");
                Check((int)sap.File.NewBlank(), "NewBlank");

                const string mat = "JAVDAN_CONCRETE_DRAFT";
                Check((int)sap.PropMaterial.SetMaterial(mat, 2), "SetMaterial");
                Check((int)sap.PropMaterial.SetMPIsotropic(mat, 4700.0 * Math.Sqrt(fc) * 1000.0, 0.2, 0.00001), "SetMPIsotropic");
                Check((int)sap.PropFrame.SetRectangle("JAVDAN_COL_DRAFT", mat, (double)colDepth.Value, (double)colWidth.Value), "SetRectangle column");
                Check((int)sap.PropFrame.SetRectangle("JAVDAN_BEAM_DRAFT", mat, (double)beamDepth.Value, (double)beamWidth.Value), "SetRectangle beam");
                Check((int)sap.PropArea.SetWall("JAVDAN_WALL_DRAFT", 0, 1, mat, (double)wallThickness.Value), "SetWall");
                Check((int)sap.PropArea.SetWall("JAVDAN_SHEARWALL_DRAFT", 0, 1, mat, (double)wallThickness.Value), "SetShearWall");
                Check((int)sap.PropArea.SetSlab("JAVDAN_SLAB_DRAFT", 0, 1, mat, (double)slabThickness.Value), "SetSlab");

                int beams = 0, columns = 0, walls = 0, slabs = 0, shortBeamSegmentsSkipped = 0;
                var columnCenters = new HashSet<string>();
                var beamKeys = new HashSet<string>();
                foreach (var group in GroupByRoleLayer(planSegments, "column"))
                {
                    foreach (var center in ClosedLoopCentroids(group.Value))
                    {
                        int floor = group.Key.Floor;
                        string key = floor + ":" + Math.Round(center[0], 4) + ":" + Math.Round(center[1], 4);
                        if (!columnCenters.Add(key)) continue;
                        string name = "";
                        double z0 = (floor - 1) * height, z1 = floor * height;
                        Check((int)sap.FrameObj.AddByCoord(center[0], center[1], z0, center[0], center[1], z1, ref name, "JAVDAN_COL_DRAFT", "CAD_COLUMN", "Global"), "Add CAD column");
                        columns++;
                    }
                }
                foreach (var s in planSegments)
                {
                    if (s.Role == "beam")
                    {
                        // Reject short annotation/section-marker edges; these are not beam centerlines.
                        double beamLength = Length(s);
                        if (beamLength < 0.50) { shortBeamSegmentsSkipped++; continue; }
                        double z = s.Floor * height; string name = "";
                        string p1 = PKey(s.X1, s.Y1), p2 = PKey(s.X2, s.Y2);
                        string beamKey = s.Floor + ":" + (String.CompareOrdinal(p1, p2) <= 0 ? p1 + ":" + p2 : p2 + ":" + p1);
                        if (!beamKeys.Add(beamKey)) continue;
                        Check((int)sap.FrameObj.AddByCoord(s.X1, s.Y1, z, s.X2, s.Y2, z, ref name, "JAVDAN_BEAM_DRAFT", "CAD_BEAM", "Global"), "Add CAD beam");
                        beams++;
                    }
                    else if (s.Role == "wall" || s.Role == "shearwall" || s.Role == "penthouse")
                    {
                        // A roof-plan wall belongs to the top storey; only an explicitly tagged penthouse rises above the roof.
                        double z0 = s.Role == "penthouse" ? stories * height : (s.Floor - 1) * height;
                        double z1 = s.Role == "penthouse" ? z0 + 3.0 : s.Floor * height;
                        double dx = s.X2 - s.X1, dy = s.Y2 - s.Y1, len = Math.Sqrt(dx * dx + dy * dy);
                        if (len < 0.05) continue;
                        double t = (double)wallThickness.Value / 2.0, nx = -dy / len * t, ny = dx / len * t;
                        double[] ax = { s.X1 + nx, s.X2 + nx, s.X2 - nx, s.X1 - nx };
                        double[] ay = { s.Y1 + ny, s.Y2 + ny, s.Y2 - ny, s.Y1 - ny };
                        double[] az = { z0, z0, z1, z1 }; string areaName = "";
                        string wallProp = s.Role == "shearwall" ? "JAVDAN_SHEARWALL_DRAFT" : "JAVDAN_WALL_DRAFT";
                        Check((int)sap.AreaObj.AddByCoord(4, ref ax, ref ay, ref az, ref areaName, wallProp, s.Role == "shearwall" ? "CAD_SHEARWALL" : "CAD_WALL", "Global"), "Add CAD wall area");
                        walls++;
                    }
                }
                foreach (var group in GroupByRoleLayer(planSegments, "slab"))
                {
                    int floor = group.Key.Floor; double z = floor * height;
                    foreach (var loop in ClosedLoops(group.Value))
                    {
                        if (loop.Count < 4 || Math.Abs(PolygonArea(loop)) < 0.25) continue;
                        double[] ax = loop.Select(p => p[0]).ToArray();
                        double[] ay = loop.Select(p => p[1]).ToArray();
                        double[] az = Enumerable.Repeat(z, loop.Count).ToArray(); string areaName = "";
                        Check((int)sap.AreaObj.AddByCoord(loop.Count, ref ax, ref ay, ref az, ref areaName, "JAVDAN_SLAB_DRAFT", "CAD_SLAB", "Global"), "Add CAD slab");
                        slabs++;
                    }
                }

                string folder = Path.GetDirectoryName(outputPath.Text);
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                Check((int)sap.File.Save(outputPath.Text), "File.Save");
                modelPath.Text = outputPath.Text;
                try { sap.View.RefreshView(0, false); } catch { }
                WriteLog("فایل EDB واقعی از هندسه لایه‌های DXF ذخیره شد: " + outputPath.Text);
                WriteLog("عناصر ایجادشده از پلان: " + beams + " تیرِ خطی با طول حداقل ۰٫۵ متر، " + columns + " ستون (از مرکز حلقه‌های بسته)، " + walls + " دیوار/دیوار برشی، " + slabs + " دال (از حلقه‌های بسته سقف).");
                if (shortBeamSegmentsSkipped > 0) WriteLog(shortBeamSegmentsSkipped + " قطعه کوتاه از لایه تیر حذف شد؛ این قطعات احتمالاً علامت/جزئیات ترسیمی‌اند، نه محور تیر.");
                WriteLog("برای نقشه‌هایی که چند پلان/جزئیات را کنار هم دارند، قبل از ساخت مدل محدوده برش X/Y هر فایل را در سایت فعال و دقیق تعیین کنید.");
                WriteLog("واحد نقشه به متر تبدیل شد؛ مبدأ کلی هندسه به صفر منتقل شد. طبقات باید در نقشه‌ها مبدأ مشترک داشته باشند.");
                WriteLog("این خروجی پیش‌نویس هندسی است: بازشوها، پله، بارها، جرم، دیافراگم، ترکیب‌بار، تکیه‌گاه‌ها، قیود طراحی و تحلیل خودکار هنوز تنظیم نشده‌اند.");
                WriteLog("قبل از تحلیل یا استفاده اجرایی، همه اعضا، اتصال‌ها، مقاطع، مصالح، تکیه‌گاه‌ها و ضوابط باید توسط مهندس محاسب کنترل شوند.");
            }
            catch (Exception ex) { WriteLog("ساخت مدل متوقف شد: " + ex.Message); }
        }

        private sealed class PlanSegment
        {
            public double X1, Y1, X2, Y2;
            public string Layer, Role;
            public int Floor;
            public bool IsRoof;
        }

        private static Dictionary<string, object> Dict(object value) => value as Dictionary<string, object>;
        private static IList List(object value) => value as IList ?? new ArrayList();
        private static double[] Point(object value)
        {
            var a = List(value); if (a.Count < 2) return null;
            return new[] { ToDouble(a[0], double.NaN), ToDouble(a[1], double.NaN) };
        }
        private static double UnitScale(string unit)
        {
            switch ((unit ?? "m").ToLowerInvariant())
            {
                case "mm": return 0.001;
                case "cm": return 0.01;
                case "inch": return 0.0254;
                default: return 1.0;
            }
        }
        private static string AutoRole(string layer)
        {
            string s = (layer ?? "").ToLowerInvariant();
            if (s.Contains("shear") || s.Contains("برشی")) return "shearwall";
            if (s.Contains("column") || s.Contains("ستون")) return "column";
            if (s.Contains("beam") || s.Contains("girder") || s.Contains("تیر")) return "beam";
            if (s.Contains("slab") || s.Contains("floor") || s.Contains("deck") || s.Contains("سقف") || s.Contains("دال")) return "slab";
            if (s.Contains("pent") || s.Contains("پنت")) return "penthouse";
            if (s.Contains("wall") || s.Contains("partition") || s.Contains("دیوار") || s.Contains("تیغه")) return "wall";
            return "ignore";
        }
        private static double Length(PlanSegment s) { double x = s.X2 - s.X1, y = s.Y2 - s.Y1; return Math.Sqrt(x * x + y * y); }
        private static bool ClipSegment(ref double x0, ref double y0, ref double x1, ref double y1, double minX, double minY, double maxX, double maxY)
        {
            double dx = x1 - x0, dy = y1 - y0, u0 = 0, u1 = 1;
            double[] p = { -dx, dx, -dy, dy };
            double[] q = { x0 - minX, maxX - x0, y0 - minY, maxY - y0 };
            for (int i = 0; i < 4; i++)
            {
                if (Math.Abs(p[i]) < 1e-12) { if (q[i] < 0) return false; continue; }
                double t = q[i] / p[i];
                if (p[i] < 0) { if (t > u1) return false; if (t > u0) u0 = t; }
                else { if (t < u0) return false; if (t < u1) u1 = t; }
            }
            double ox = x0, oy = y0;
            x0 = ox + u0 * dx; y0 = oy + u0 * dy;
            x1 = ox + u1 * dx; y1 = oy + u1 * dy;
            return Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0)) > 1e-9;
        }
        private sealed class RoleLayerKey : IEquatable<RoleLayerKey>
        {
            public int Floor; public string Role, Layer;
            public bool Equals(RoleLayerKey other) => other != null && Floor == other.Floor && Role == other.Role && Layer == other.Layer;
            public override bool Equals(object obj) => Equals(obj as RoleLayerKey);
            public override int GetHashCode() => (Floor * 397) ^ (Role ?? "").GetHashCode() ^ (Layer ?? "").GetHashCode();
        }
        private static Dictionary<RoleLayerKey, List<PlanSegment>> GroupByRoleLayer(List<PlanSegment> items, string role)
        {
            var result = new Dictionary<RoleLayerKey, List<PlanSegment>>();
            foreach (var s in items)
            {
                if (s.Role != role) continue;
                var key = new RoleLayerKey { Floor = s.Floor, Role = s.Role, Layer = s.Layer };
                if (!result.ContainsKey(key)) result[key] = new List<PlanSegment>();
                result[key].Add(s);
            }
            return result;
        }
        private static string PKey(double x, double y) => Math.Round(x, 4).ToString("0.0000", System.Globalization.CultureInfo.InvariantCulture) + ":" + Math.Round(y, 4).ToString("0.0000", System.Globalization.CultureInfo.InvariantCulture);
        private static List<List<double[]>> ClosedLoops(List<PlanSegment> segs)
        {
            var adjacency = new Dictionary<string, List<int>>();
            for (int i = 0; i < segs.Count; i++)
            {
                string a = PKey(segs[i].X1, segs[i].Y1), b = PKey(segs[i].X2, segs[i].Y2);
                if (!adjacency.ContainsKey(a)) adjacency[a] = new List<int>();
                if (!adjacency.ContainsKey(b)) adjacency[b] = new List<int>();
                adjacency[a].Add(i); adjacency[b].Add(i);
            }
            var used = new HashSet<int>(); var loops = new List<List<double[]>>();
            for (int seed = 0; seed < segs.Count; seed++)
            {
                if (used.Contains(seed)) continue;
                var path = new List<double[]> { new[] { segs[seed].X1, segs[seed].Y1 }, new[] { segs[seed].X2, segs[seed].Y2 } };
                used.Add(seed); string start = PKey(path[0][0], path[0][1]), current = PKey(path[1][0], path[1][1]);
                int guard = 0, previousEdge = seed; bool closed = false;
                while (guard++ < segs.Count + 2)
                {
                    if (current == start) { closed = true; break; }
                    if (!adjacency.ContainsKey(current) || adjacency[current].Count != 2) break;
                    int next = adjacency[current][0] == previousEdge ? adjacency[current][1] : adjacency[current][0];
                    if (used.Contains(next)) break;
                    used.Add(next); previousEdge = next;
                    var n = segs[next];
                    double[] point = PKey(n.X1, n.Y1) == current ? new[] { n.X2, n.Y2 } : new[] { n.X1, n.Y1 };
                    path.Add(point); current = PKey(point[0], point[1]);
                }
                if (closed && path.Count >= 4) { path.RemoveAt(path.Count - 1); loops.Add(path); }
            }
            return loops;
        }
        private static List<double[]> ClosedLoopCentroids(List<PlanSegment> segs)
        {
            var result = new List<double[]>();
            foreach (var loop in ClosedLoops(segs))
            {
                double x = 0, y = 0; foreach (var p in loop) { x += p[0]; y += p[1]; }
                if (loop.Count > 0) result.Add(new[] { x / loop.Count, y / loop.Count });
            }
            return result;
        }
        private static double PolygonArea(List<double[]> p)
        {
            double a = 0; for (int i = 0; i < p.Count; i++) { var q = p[(i + 1) % p.Count]; a += p[i][0] * q[1] - q[0] * p[i][1]; }
            return a / 2.0;
        }

        private double GetConcreteFc()
        {
            var inputs = package.ContainsKey("inputs") ? package["inputs"] as Dictionary<string, object> : null;
            if (inputs == null || !inputs.ContainsKey("fc") || string.IsNullOrWhiteSpace(Convert.ToString(inputs["fc"])))
                throw new Exception("مقاومت فشاری بتن (fc) را در اطلاعات مدل سایت وارد و بسته JSON را دوباره صادر کنید؛ مقدار پیش‌فرض حدس زده نمی‌شود.");
            double fc = ToDouble(inputs["fc"], double.NaN);
            if (double.IsNaN(fc) || fc < 10 || fc > 100) throw new Exception("مقاومت فشاری بتن خارج از محدوده کنترل اولیه است.");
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
        private static string GetString(Dictionary<string, object> d, string key, string fallback) => d != null && d.ContainsKey(key) ? Convert.ToString(d[key]) : fallback;
        private static double ToDouble(object value, double fallback) { double n; return double.TryParse(Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out n) ? n : fallback; }
        private static void Check(int code, string operation) { if (code != 0) throw new Exception(operation + " با کد خطای CSI API برابر " + code + " متوقف شد."); }
        private void WriteLog(string message) { if (log.InvokeRequired) { log.Invoke(new Action<string>(WriteLog), message); return; } log.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + message + Environment.NewLine); }
    }
}