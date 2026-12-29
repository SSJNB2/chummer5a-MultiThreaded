using System;
using System.Drawing;
using System.Windows.Forms;
using Chummer.Controls.Shared.Components;

namespace Chummer.Controls.Shared
{
    public class TableLayoutPanelSpecial : TableLayoutPanel
    {
        public LogicalLabelWithToolTip _lblToolTip = null;
        public string ToolTipText => _lblToolTip.ToolTipText;
        public LogicalLabelWithToolTip _lblModifiedRating = null;
        public string ModifiedRatingToolTipText => _lblModifiedRating.ToolTipText;
        public LogicalNumericUpDownEx _nudSkill = null;
        public LogicalNumericUpDownEx NUDSkill => _nudSkill;
        public LogicalNumericUpDownEx _nudKarma = null;
        public LogicalNumericUpDownEx NUDKarma => _nudKarma;


        public TableLayoutPanelSpecial() : base()
        {
        }

        protected override void OnMouseHover(EventArgs e)
        {
            base.OnMouseHover(e);
            if (_lblToolTip != null && _lblToolTip.ToolTipObject == null)
            {
                _lblToolTip.UpdateToolTipParent(FindForm());
            }
            if (_lblModifiedRating != null && _lblModifiedRating.ToolTipObject == null)
            {
                _lblModifiedRating.UpdateToolTipParent(FindForm());
            }
            Point point = PointToClient(Control.MousePosition);
            if (_lblToolTip.Bounds.Contains(point))
            {
                _lblToolTip.ToolTipObject.Show(ToolTipText.CleanForHtml(), this, point.X, point.Y + 20);
            }
            else if (_lblModifiedRating != null && _lblModifiedRating.Bounds.Contains(point))
            {
                _lblModifiedRating.ToolTipObject.Show(ModifiedRatingToolTipText.CleanForHtml(), this, point.X, point.Y + 20);
            }
        }
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_lblToolTip != null && _lblToolTip.ToolTipObject != null)
            {
                _lblToolTip.ToolTipObject.Hide(this);
            }
            if (_lblModifiedRating != null && _lblModifiedRating.ToolTipObject != null)
            {
                _lblModifiedRating.ToolTipObject.Hide(this);
            }
        }
        public TableLayoutPanelSpecial(LogicalLabelWithToolTip lblToolTip,
                                       LogicalLabelWithToolTip lblModifiedRating,
                                       LogicalNumericUpDownEx nudSkill,
                                       LogicalNumericUpDownEx nudKarma) : base()
        {
            _lblToolTip = lblToolTip;
            _lblModifiedRating = lblModifiedRating;
            _nudSkill = nudSkill;
            _nudKarma = nudKarma;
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
            if (lblModifiedRating != null)
            {
                lblModifiedRating.TextChanged += (sender, e) =>
                {
                    PerformLayout();
                    Invalidate();
                };
            }
            if (_nudSkill != null)
            {
                _nudSkill.UpDownEdit.TextChanged += (sender, e) =>
                {
                    PerformLayout();
                    Invalidate();
                };
            }
            if (_nudKarma != null)
            {
                _nudKarma.UpDownEdit.TextChanged += (sender, e) =>
                {
                    PerformLayout();
                    Invalidate();
                };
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
            _lblModifiedRating?.UpdateToolTipParent(frmParent);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (_lblToolTip != null)
            {
                _lblToolTip.Enabled = Enabled;
                _lblToolTip.OnPaint(e);
                
                if (_lblModifiedRating != null)
                {
                    _lblModifiedRating.Enabled = Enabled;
                    _lblModifiedRating.OnPaint(e);
                }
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

            if (_lblModifiedRating != null && ColumnStyles.Count > 4)
            {
                int intLabelWidth = Math.Max(_lblModifiedRating.PreferredWidth, _lblModifiedRating.MinimumSize.Width);
                int intColumnWidth = intLabelWidth + _lblModifiedRating.Margin.Horizontal;
                ColumnStyles[4] = new ColumnStyle(SizeType.Absolute, intColumnWidth);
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

            if (_lblModifiedRating != null && aintColumnWidths.Length > 4)
            {
                int intCellLeft = 0;
                for (int i = 0; i < 4; i++)
                    intCellLeft += aintColumnWidths[i];
                int intCellWidths = aintColumnWidths[4];
                Padding objMarginModifiedRating = _lblModifiedRating.Margin;
                _lblModifiedRating.Bounds = new Rectangle(
                    intCellLeft + objMarginModifiedRating.Left,
                    DisplayRectangle.Top + Math.Max(objMarginModifiedRating.Top, (intCellHeight - _lblModifiedRating.PreferredHeight) / 2),
                    Math.Max(0, intCellWidths - objMarginModifiedRating.Horizontal),
                    Math.Max(_lblModifiedRating.PreferredHeight, intCellHeight - objMarginModifiedRating.Vertical));
            }
        }
    }
}