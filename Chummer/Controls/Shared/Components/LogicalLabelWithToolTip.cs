/*  This file is part of Chummer5a.
 *
 *  Chummer5a is free software: you can redistribute it and/or modify
 *  it under the terms of the GNU General Public License as published by
 *  the Free Software Foundation, either version 3 of the License, or
 *  (at your option) any later version.
 *
 *  Chummer5a is distributed in the hope that it will be useful,
 *  but WITHOUT ANY WARRANTY; without even the implied warranty of
 *  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 *  GNU General Public License for more details.
 *
 *  You should have received a copy of the GNU General Public License
 *  along with Chummer5a.  If not, see <http://www.gnu.org/licenses/>.
 *
 *  You can obtain the full source code for Chummer5a at
 *  https://github.com/chummer5a/chummer5a
 */

using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chummer
{
    public class LogicalLabelWithToolTip : LogicalLabel, IControlWithToolTip
    {
        private readonly int _intToolTipWrap;

        private ToolTip _objToolTip = new ToolTip();

        public ToolTip ToolTipObject => _objToolTip;

        private string _strToolTipText = string.Empty;

        private Form _frmParent;

        private AnchorStyles _eAnchor = AnchorStyles.Top | AnchorStyles.Left;
        private ContextMenuStrip _cmsContextMenuStrip;
        private int _intTabIndex;

        public AnchorStyles Anchor
        {
            get => _eAnchor;
            set => _eAnchor = value;
        }

        public ContextMenuStrip ContextMenuStrip
        {
            get => _cmsContextMenuStrip;
            set => _cmsContextMenuStrip = value;
        }

        public Point Location
        {
            get => Bounds.Location;
            set
            {
                Rectangle objBounds = Bounds;
                objBounds.Location = value;
                Bounds = objBounds;
            }
        }

        public Size Size
        {
            get => Bounds.Size;
            set
            {
                Rectangle objBounds = Bounds;
                objBounds.Size = value;
                Bounds = objBounds;
            }
        }

        public int TabIndex
        {
            get => _intTabIndex;
            set => _intTabIndex = value;
        }
        public string ToolTipText
        {
            // ReSharper disable once UnusedMember.Global
            // Used by databinding
            get => _strToolTipText;
            set
            {
                value = _intToolTipWrap > 0 ? value.WordWrap(_intToolTipWrap) : value.WordWrap();
                if (Interlocked.Exchange(ref _strToolTipText, value) == value)
                    return;
                // _objToolTip?.SetToolTip(_frmParent, value.CleanForHtml());
                _objToolTip?.SetToolTip(_frmParent, value);
            }
        }

        public Task SetToolTipTextAsync(string value, CancellationToken token = default)
        {
            if (token.IsCancellationRequested)
                return Task.FromCanceled(token);
            value = _intToolTipWrap > 0 ? value.WordWrap(_intToolTipWrap) : value.WordWrap();
            return Interlocked.Exchange(ref _strToolTipText, value) != value
                ? SetToolTipTextAsyncForm(value, token)
                : Task.CompletedTask;
        }

        public Task SetToolTipTextAsyncForm(string value, CancellationToken token = default)
        {
            _objToolTip.SetToolTip(_frmParent, value);
            return Task.CompletedTask;
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public LogicalLabelWithToolTip(int intToolTipWrap, Form frmParent) : base()
        {
            _intToolTipWrap = intToolTipWrap;
            _frmParent = frmParent;
            _objToolTip = ToolTipFactory.GetToolTipForForm(frmParent);
        }


        public void UpdateToolTipParent(Form frmParent)
        {
            if (Interlocked.Exchange(ref _frmParent, frmParent) != _frmParent)
            {
                ToolTip objOldToolTip = Interlocked.Exchange(ref _objToolTip, ToolTipFactory.GetToolTipForForm(_frmParent));
                if (objOldToolTip != null || !string.IsNullOrEmpty(_strToolTipText))
                    _objToolTip?.SetToolTip(_frmParent, _strToolTipText);
            }
        }

        public void UpdateToolTipParent()
        {
            return;
        }
        public void OnPaint(PaintEventArgs e)
        {
            base.Paint(e.Graphics, Font ?? Control.DefaultFont);
            _objToolTip?.SetToolTip(_frmParent, _strToolTipText);

        }
    }
}
