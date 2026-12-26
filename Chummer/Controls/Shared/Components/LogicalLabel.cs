using System;
using System.Drawing;
using System.Windows.Forms;

namespace Chummer
{
    public class LogicalLabel
    {
        private string _strText = string.Empty;
        private Font _fntFont = Control.DefaultFont;
        private Color _objForeColor = SystemColors.ControlText;
        private Color _objBackColor = Color.Transparent;
        private bool _blnVisible = true;
        private bool _blnEnabled = true;
        private bool _blnAutoSize = true;
        private ContentAlignment _eTextAlign = ContentAlignment.TopLeft;
        private Padding _objMargin = new Padding(3);
        private Size _objMinimumSize = Size.Empty;
        private Rectangle _objBounds = Rectangle.Empty;
        private string _strToolTipText = string.Empty;

        public event EventHandler TextChanged;
        public event EventHandler FontChanged;
        public event EventHandler ForeColorChanged;
        public event EventHandler Click;

        public string Name { get; set; }

        public string Text
        {
            get => _strText;
            set
            {
                value = value ?? string.Empty;
                if (_strText == value)
                    return;
                _strText = value;
                TextChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public Font Font
        {
            get => _fntFont;
            set
            {
                value = value ?? Control.DefaultFont;
                if (ReferenceEquals(_fntFont, value))
                    return;
                _fntFont = value;
                FontChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public Color ForeColor
        {
            get => _objForeColor;
            set
            {
                if (_objForeColor == value)
                    return;
                _objForeColor = value;
                ForeColorChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public Color BackColor
        {
            get => _objBackColor;
            set => _objBackColor = value;
        }

        public bool Visible
        {
            get => _blnVisible;
            set => _blnVisible = value;
        }

        public bool Enabled
        {
            get => _blnEnabled;
            set => _blnEnabled = value;
        }

        public bool AutoSize
        {
            get => _blnAutoSize;
            set => _blnAutoSize = value;
        }

        public ContentAlignment TextAlign
        {
            get => _eTextAlign;
            set => _eTextAlign = value;
        }

        public Padding Margin
        {
            get => _objMargin;
            set => _objMargin = value;
        }

        public Size MinimumSize
        {
            get => _objMinimumSize;
            set => _objMinimumSize = value;
        }

        public Rectangle Bounds
        {
            get => _objBounds;
            set => _objBounds = value;
        }

        public string ToolTipText
        {
            get => _strToolTipText;
            set => _strToolTipText = value ?? string.Empty;
        }

        public int PreferredWidth
        {
            get
            {
                Size objSize = Measure();
                return Math.Max(objSize.Width, _objMinimumSize.Width);
            }
        }

        public int PreferredHeight
        {
            get
            {
                Size objSize = Measure();
                return Math.Max(objSize.Height, _objMinimumSize.Height);
            }
        }

        public Size GetPreferredSize()
        {
            return new Size(PreferredWidth, PreferredHeight);
        }

        public bool Contains(Point pt)
        {
            return _blnVisible && _objBounds.Contains(pt);
        }

        public void Paint(Graphics g, Font fntFallback)
        {
            if (!_blnVisible || g == null)
                return;

            if (_objBackColor.A > 0)
            {
                using (SolidBrush objBrush = new SolidBrush(_objBackColor))
                    g.FillRectangle(objBrush, _objBounds);
            }

            Font fntUse = _fntFont ?? fntFallback ?? Control.DefaultFont;
            TextFormatFlags eFlags = TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis;
            switch (_eTextAlign)
            {
                case ContentAlignment.MiddleLeft:
                case ContentAlignment.MiddleCenter:
                case ContentAlignment.MiddleRight:
                    eFlags |= TextFormatFlags.VerticalCenter;
                    break;
                case ContentAlignment.BottomLeft:
                case ContentAlignment.BottomCenter:
                case ContentAlignment.BottomRight:
                    eFlags |= TextFormatFlags.Bottom;
                    break;
            }
            switch (_eTextAlign)
            {
                case ContentAlignment.TopCenter:
                case ContentAlignment.MiddleCenter:
                case ContentAlignment.BottomCenter:
                    eFlags |= TextFormatFlags.HorizontalCenter;
                    break;
                case ContentAlignment.TopRight:
                case ContentAlignment.MiddleRight:
                case ContentAlignment.BottomRight:
                    eFlags |= TextFormatFlags.Right;
                    break;
            }

            Color objTextColor = _blnEnabled ? _objForeColor : SystemColors.GrayText;
            TextRenderer.DrawText(g, _strText, fntUse, _objBounds, objTextColor, eFlags);
        }

        public void RaiseClick()
        {
            Click?.Invoke(this, EventArgs.Empty);
        }

        private Size Measure()
        {
            Font fntUse = _fntFont ?? Control.DefaultFont;
            Size objText = TextRenderer.MeasureText(_strText, fntUse);
            return new Size(
                Math.Max(objText.Width, _objMinimumSize.Width),
                Math.Max(objText.Height, _objMinimumSize.Height));
        }
    }
}