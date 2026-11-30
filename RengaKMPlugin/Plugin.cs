using Renga;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

// Устраняем неоднозначность имен
using Color = System.Drawing.Color;
using FontStyle = System.Drawing.FontStyle;

namespace RengaKMPlugin
{
    public class Plugin : Renga.IPlugin
    {
        private IApplication m_app;
        private readonly List<Renga.ActionEventSource> m_eventSources = new List<Renga.ActionEventSource>();
        private WeldingConfig _config;
        private string _pluginFolder;

        public bool Initialize(string pluginFolder)
        {
            try
            {
                _pluginFolder = pluginFolder;
                m_app = new Renga.Application();
                var ui = m_app.UI;

                _config = ConfigManager.Load();

                var actionMain = ui.CreateAction();
                actionMain.DisplayName = "Сварной шов";
                actionMain.ToolTip = "Выбрать тип шва или открыть настройки";

                // Загружаем или создаем иконку для панели Renga
                actionMain.Icon = CreateOrLoadRengaImage(ui, "icon.png", "W", Color.FromArgb(230, 74, 70));

                var eventsMain = new Renga.ActionEventSource(actionMain);
                eventsMain.Triggered += (s, e) => ShowContextMenu();
                m_eventSources.Add(eventsMain);

                ui.AddToolButtonToActionsPanel(actionMain, ViewType.ViewType_Drawing);

                return true;
            }
            catch (Exception ex)
            {
                File.WriteAllText(Path.Combine(pluginFolder, "init_error.log"), ex.ToString());
                return false;
            }
        }

        private void ShowContextMenu()
        {
            var menu = new ContextMenuStrip();
            menu.Font = new Font("Segoe UI", 9);
            menu.ShowImageMargin = true;
            menu.ImageScalingSize = new Size(24, 24);

            var itemMounting = new ToolStripMenuItem("Монтажный шов");
            itemMounting.Image = GetMenuImage("icon_mounting.png", "M", Color.FromArgb(230, 74, 70));
            itemMounting.Click += (s, e) => ApplyWeld(WeldType.Mounting);

            var itemFactory = new ToolStripMenuItem("Заводской шов");
            itemFactory.Image = GetMenuImage("icon_factory.png", "F", Color.FromArgb(74, 85, 104));
            itemFactory.Click += (s, e) => ApplyWeld(WeldType.Factory);

            var itemSettings = new ToolStripMenuItem("Настройки...");
            itemSettings.Image = GetMenuImage("icon_settings.png", "S", Color.Gray);
            itemSettings.Click += (s, e) => OpenSettings();

            menu.Items.Add(itemMounting);
            menu.Items.Add(itemFactory);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(itemSettings);

            menu.Show(Cursor.Position);
        }

        private Renga.IImage CreateOrLoadRengaImage(IUI ui, string fileName, string letter, Color bgColor)
        {
            string path = Path.Combine(_pluginFolder, fileName);
            EnsureIconExists(path, letter, bgColor); // Создаем файл, если его нет

            if (File.Exists(path))
            {
                try
                {
                    Renga.IImage img = ui.CreateImage();
                    img.LoadFromFile(path);
                    return img;
                }
                catch { }
            }
            return null;
        }

        private Image GetMenuImage(string fileName, string letter, Color bgColor)
        {
            string path = Path.Combine(_pluginFolder, fileName);
            EnsureIconExists(path, letter, bgColor); // Создаем файл, если его нет

            if (File.Exists(path))
            {
                try
                {
                    byte[] bytes = File.ReadAllBytes(path);
                    using (var ms = new MemoryStream(bytes))
                        return Image.FromStream(ms);
                }
                catch { }
            }
            return null;
        }

        private void EnsureIconExists(string path, string letter, Color bgColor)
        {
            if (File.Exists(path)) return;
            try
            {
                using (var bmp = new Bitmap(32, 32))
                {
                    using (var g = Graphics.FromImage(bmp))
                    {
                        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                        g.Clear(Color.Transparent);
                        using (var brush = new SolidBrush(bgColor))
                            g.FillEllipse(brush, 2, 2, 28, 28);
                        using (var font = new Font("Segoe UI", 14, FontStyle.Bold))
                        using (var brush = new SolidBrush(Color.White))
                        {
                            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                            g.DrawString(letter, font, brush, new Rectangle(0, 0, 32, 32), sf);
                        }
                    }
                    bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
                }
            }
            catch { }
        }

        private void ApplyWeld(WeldType type)
        {
            if (m_app.ActiveView?.Type != ViewType.ViewType_Drawing) return;

            Array sel = m_app.Selection.GetSelectedObjects();
            if (sel == null || sel.Length == 0)
            {
                MessageBox.Show("Выделите линию (или полилинию) на чертеже.", "Сварной шов", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _config.Type = type;
            try
            {
                bool ok = WeldLineReplacer.Replace(m_app, _config);
                if (!ok) MessageBox.Show("Не удалось выполнить замену.", "Сварной шов");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Сварной шов");
            }
        }

        private void OpenSettings()
        {
            using (var form = new WeldSettingsForm(_config))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _config = form.Config;
                }
            }
        }

        public void Stop()
        {
            foreach (var es in m_eventSources) es.Dispose();
            m_eventSources.Clear();
        }
    }
}