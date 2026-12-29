using System.Windows.Forms;
using System.Drawing;
using System;

namespace Chummer.Controls.Shared.Components
{

    public sealed class UpDownEdit : TextBox
    {
        private readonly LogicalUpDownBase _owner;

        public Padding MarginDefault => DefaultMargin;
        // public event EventHandler ValueChanged
        // {
        //     add { OnTextChanged += value; }
        //     remove { OnTextChanged -= value; }
        // }
        public event EventHandler ValueChanged
        {
            add => TextChanged += value;
            remove => TextChanged -= value;
        }

        public UpDownEdit(LogicalUpDownBase owner)
        {
            _owner = owner;
            BorderStyle = BorderStyle.None;
            AutoSize = false;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            _owner.OnTextBoxKeyDown(e);
            if (!e.Handled)
                base.OnKeyDown(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            _owner.OnTextBoxMouseWheel(e);
            if (e is HandledMouseEventArgs hme && hme.Handled)
                return;
            base.OnMouseWheel(e);
        }

        public bool ShouldSerializeBackColor()
        {
            return BackColor != SystemColors.Control;
        }

        public void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);
        }
    }
}