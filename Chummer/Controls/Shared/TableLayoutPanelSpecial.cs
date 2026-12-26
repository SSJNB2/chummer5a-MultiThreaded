using System;
using System.Drawing;
using System.Windows.Forms;

namespace Chummer.Controls.Shared
{
    public class TableLayoutPanelSpecial : TableLayoutPanel
    {
        public LogicalLabelWithToolTip _lblToolTip = null;
        public string ToolTipText => _lblToolTip.ToolTipText;

        public TableLayoutPanelSpecial() : base()
        {
        }

        protected override void OnMouseHover(EventArgs e)
        {
            base.OnMouseHover(e);
            if (_lblToolTip == null || _lblToolTip.ToolTipObject == null)
            {
                _lblToolTip.UpdateToolTipParent(FindForm());
            }
            Point point = PointToClient(Control.MousePosition);
            if (_lblToolTip.Bounds.Contains(point))
            {
                _lblToolTip.ToolTipObject.Show(ToolTipText.CleanForHtml(), this, point.X, point.Y + 20);
            }
        }
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_lblToolTip != null && _lblToolTip.ToolTipObject != null)
            {
                _lblToolTip.ToolTipObject.Hide(this);
            }
        }
        public TableLayoutPanelSpecial(LogicalLabelWithToolTip lblToolTip) : base()
        {
            _lblToolTip = lblToolTip;
            if (lblToolTip != null)
            {
                _lblToolTip.TextChanged += (sender, e) =>
                {
                    PerformLayout();
                    Invalidate();
                };
                _lblToolTip.FontChanged += (sender, e) =>
                {
                    PerformLayout();
                    Invalidate();
                };
                _lblToolTip.ForeColorChanged += (sender, e) => Invalidate();
            }
        }
        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            _lblToolTip?.UpdateToolTipParent(FindForm());
            if (_lblToolTip != null && Parent != null
                && ReferenceEquals(_lblToolTip.Font, Control.DefaultFont))
            {
                _lblToolTip.Font = Parent.Font;
            }
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            if (_lblToolTip != null)
                _lblToolTip.Enabled = Enabled;
            Invalidate();
        }

        public void UpdateToolTipParent(Form frmParent)
        {
            _lblToolTip?.UpdateToolTipParent(frmParent);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (_lblToolTip != null)
            {
                _lblToolTip.Enabled = Enabled;
                _lblToolTip.OnPaint(e);
            }
        }
        protected override void OnLayout(LayoutEventArgs levent)
        {
            if (_lblToolTip != null && ColumnStyles.Count > 0)
            {
                int intLabelWidth = Math.Max(_lblToolTip.PreferredWidth, _lblToolTip.MinimumSize.Width);
                int intColumnWidth = intLabelWidth + _lblToolTip.Margin.Horizontal;
                ColumnStyles[0] = new ColumnStyle(SizeType.Absolute, intColumnWidth);
            }

            base.OnLayout(levent);

            if (_lblToolTip == null)
                return;

            int[] aintColumnWidths = GetColumnWidths();
            int[] aintRowHeights = GetRowHeights();
            int intCellWidth = aintColumnWidths.Length > 0 ? aintColumnWidths[0] : _lblToolTip.PreferredWidth;
            int intCellHeight = aintRowHeights.Length > 0 ? aintRowHeights[0] : _lblToolTip.PreferredHeight;
            Padding objMargin = _lblToolTip.Margin;
            _lblToolTip.Bounds = new Rectangle(
                DisplayRectangle.Left + objMargin.Left,
                DisplayRectangle.Top + Math.Max(objMargin.Top, (intCellHeight - _lblToolTip.PreferredHeight) / 2),
                Math.Max(0, intCellWidth - objMargin.Horizontal),
                Math.Max(_lblToolTip.PreferredHeight, intCellHeight - objMargin.Vertical));
        }
    }
}