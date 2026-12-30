// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// This file is based on the UpDownBase control from the .NET Framework.

//TODO: Support UIA providers
using System.ComponentModel;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Windows.Forms.Layout;
using System.Windows.Forms.VisualStyles;
using System.Diagnostics;
using Microsoft.Win32;

namespace Chummer.Controls.Shared.Components
{

    /// <summary>
    ///  Implements the basic functionality required by an up-down control.
    /// </summary>
    // 
    public abstract partial class LogicalUpDownBase
    {
        // For compatability with controls
        private Control parent = null;
        public Control Parent
        {
             get => parent;
             set { if (parent != value)
            {
                parent = value;
                ParentChanged(parent);
            }}
        }
        // TODO make parent class handle this
        // protected internal bool ValidationCancelled => Parent.ValidationCancelled();
        protected internal bool ValidationCancelled => false;
        protected internal int WHEEL_DELTA => SystemInformation.MouseWheelScrollDelta;
        // ControlStyles is a bitwise flag enum meant for styling controls
        ControlStyles _controlStyle = new ControlStyles();
        protected Rectangle _bounds = new Rectangle();
        public Rectangle Bounds
        {
            get => _bounds;
            set
            {
                if (_bounds == value)
                    return;
                _bounds = value;
                _width = value.Width;
                _height = value.Height;
                _clientSize = value.Size;
                ApplyChildBounds();
            }
        }
        private bool ApplyingChildBounds = false;
        internal void ApplyChildBounds()
        {
            if (ApplyingChildBounds)
                return;
            ApplyingChildBounds = true;
            try 
            {
                PositionControls();
                if (_upDownEdit != null)
                {
                    Rectangle objEditBounds = _upDownEdit.Bounds;
                    objEditBounds.Offset(_bounds.Location);
                    _upDownEdit.Bounds = objEditBounds;
                }
                if (_upDownButtons != null)
                {
                    Rectangle objButtonBounds = _upDownButtons.Bounds;
                    objButtonBounds.Offset(_bounds.Location);
                    _upDownButtons.Bounds = objButtonBounds;
                }
            }
            finally
            {
                ApplyingChildBounds = false;
            }
        }
        
        // No longer a control so we need to use the parent's LogicalToDeviceUnits method if it exists
        int LogicalToDeviceUnits(int value) => LogicalToDeviceUnitsFunc(value);
        private int LogicalToDeviceUnitsFunc(int value)
        {
            if (null != Parent)
                return Parent.LogicalToDeviceUnits(value);
            return 0;
        }
        private const int DefaultWheelScrollLinesPerPage = 1;
        private const int DefaultButtonsWidth = 16;
        private const int DefaultControlWidth = 120;
        protected Padding margin = Padding.Empty;
        protected string _name = string.Empty;
        public string Name
        {
            get => _name;
            set => _name = value;
        }
        // TODO Handle anchor
        protected AnchorStyles _anchor = AnchorStyles.None;
        public AnchorStyles Anchor
        {
            get => _anchor;
            set => _anchor = value;
        }
        // TODO Handle visible
        protected bool _visible = true;
        public bool Visible
        {
            get => _visible;
            set => _visible = value;
        }

        // width of custom border we draw when themed
        private const int ThemedBorderWidth = 1;

        // Modern (Net11+) chrome geometry. The edit and button group share the border thickness and
        // internal chrome inset used by TextBoxBase; only the gap between the two buttons is additional.
        private const int ModernButtonGroupSpacingLogical = 2;
        private const int ModernFocusBandHeight = 4;
        // Thickness, in DIPs, of the modern focus edge.
        private const int ModernFocusEdgeThickness = 2;
        private const BorderStyle DefaultBorderStyle = BorderStyle.Fixed3D;
        private const LeftRightAlignment DefaultUpDownAlign = LeftRightAlignment.Right;
        private const int DefaultTimerInterval = 500;

        // Child controls
        internal UpDownEdit _upDownEdit;
        public UpDownEdit UpDownEdit => _upDownEdit;
        internal LogicalUpDownButtons _upDownButtons;
        internal LogicalUpDownButtons UpDownButtons => _upDownButtons;
        public TextBox TextBox => _upDownEdit;

        protected int _width = 0;
        public int Width => _width;
        private LeftRightAlignment _upDownAlign = DefaultUpDownAlign;

        /// <summary>
        ///  The current border for this edit control.
        /// </summary>
        private BorderStyle _borderStyle = DefaultBorderStyle;
        // Not used in the dotnet4.8 version
        // private AnimatedFocusIndicatorRenderer? _focusIndicatorRenderer;

        // Mouse wheel movement
        private int _wheelDelta = 0;
        private bool _doubleClickFired = false;
        internal int _defaultButtonsWidth = DefaultButtonsWidth;

        public virtual void OnKeyDown(KeyEventArgs e) => OnTextBoxKeyDown(e);
        // TODO Handle key press
        // public void KeyPress(object source, KeyPressEventArgs e) => OnTextBoxKeyPress(source, e);
        public virtual void KeyPress(object source, KeyPressEventArgs e)
        {
            // TODO Handle key press
        }
        public virtual void TextChanged(EventArgs e) => OnTextBoxTextChanged(e);
        public virtual void LostFocus(EventArgs e) => OnTextBoxLostFocus(e);
        public virtual void Resize(EventArgs e) => OnTextBoxResize(e);
        public virtual void UpDown(UpDownEventArgs e) => OnUpDown(e);

        // Added for compatability with controls
        protected Font _font = new Font("Segoe UI", 9.0f);

        protected int _fontHeight = 0;
        protected bool _enabled = true;
        protected int _height = 0;
        protected Size _clientSize = new Size(0, 0);
        protected Padding _padding = new Padding(0);
        protected bool _ishandlecreated = false;
        // Only refers to numbers, so RTL matters not
        // protected bool _rtltranslateleftright = false; // ?
        public Font Font
        {
            get => _font;
            set => _font = value;
        }
        public int FontHeight
        {
            get
            {
                return _fontHeight > 0 ? _fontHeight : Font.Height;
            }
            set
            {
                _fontHeight = value;
            }
        }
        public bool Enabled
        {
            get => _enabled;
            set 
            { 
                _enabled = value;
                if (Parent != null)
                    Parent.Invalidate();
            }
        }
        public virtual int Height 
        {
            get 
            {
                return _height; 
            }
            set 
            {
                _height = value;
            }
        }
        public Size ClientSize => _clientSize;
        public new Padding Padding
        {
            get => _padding;
            set => _padding = value;
        }
        public bool IsHandleCreated => _ishandlecreated;
        // Only refers to numbers, so RTL matters not
        // public bool RTLTranslateLeftRight => _rtltranslateleftright;


        /// <summary>
        ///  Initializes a new instance of the <see cref="UpDownBase"/> class.
        /// </summary>
        public LogicalUpDownBase(Control parent)
        {
            Parent = parent;
            _upDownButtons = new LogicalUpDownButtons(this);

            _upDownEdit = new UpDownEdit(this)
            {
                BorderStyle = BorderStyle.None,
                AutoSize = false
            };
            Margin = _upDownEdit.MarginDefault;
            _width = ClientSize.Width;
            _defaultButtonsWidth = LogicalToDeviceUnits(DefaultButtonsWidth);
            bool TabStop = false;
            Size Size = new Size(_defaultButtonsWidth, PreferredHeight);


            // Controls.AddRange([_upDownButtons, _upDownEdit]);

            SetStyle(ControlStyles.Opaque
                | ControlStyles.FixedHeight
                | ControlStyles.ResizeRedraw, true);

            SetStyle(ControlStyles.StandardClick, false);
            SetStyle(ControlStyles.UseTextForAccessibility, false);
        }

        public bool AutoScroll
        {
            get => false;
            set
            {
                // Don't allow AutoScroll to be set to anything
            }
        }

        // Imported Variables
        public enum ControlStyles
        {
            /// <summary>
            ///  Indicates whether the control is a container-like control.
            /// </summary>
            ContainerControl = 0x00000001,
        
            /// <summary>
            ///  The control paints itself; WM_PAINT and WM_ERASEBKGND messages are not
            ///  passed on to the underlying NativeWindow.
            ///  This style only applies to subclasses of Control.
            /// </summary>
            UserPaint = 0x00000002,
        
            /// <summary>
            ///  If specified, a PaintBackground event will not be raised,
            ///  OnPaintBackground will not be called, and Invalidate() will not
            ///  invalidate the background of the HWND.
            /// </summary>
            Opaque = 0x00000004,
        
            /// <summary>
            ///  The control is completely redrawn when it is resized.
            /// </summary>
            ResizeRedraw = 0x00000010,
        
            /// <summary>
            ///  The control has a fixed width.
            /// </summary>
            FixedWidth = 0x00000020,
        
            /// <summary>
            ///  The control has a fixed height.
            /// </summary>
            FixedHeight = 0x00000040,
        
            /// <summary>
            ///  If set, windows forms calls OnClick and raises the Click event when the
            ///  control is clicked (unless it's the second click of a double-click and
            ///  StandardDoubleClick is specified).
            ///  Regardless of this style, the control may call OnClick directly.
            /// </summary>
            StandardClick = 0x00000100,
        
            /// <summary>
            ///  The control can get the focus.
            /// </summary>
            Selectable = 0x00000200,
        
            /// <summary>
            ///  The control does its own mouse processing; WM_MOUSEDOWN, WM_MOUSEMOVE,
            ///  and WM_MOUSEUP messages are not passed on to the underlying NativeWindow.
            /// </summary>
            UserMouse = 0x00000400,
        
            /// <summary>
            ///  If the BackColor is set to a color whose alpha component is less than
            ///  255 (i.e., BackColor.A is less than 255), OnPaintBackground will simulate
            ///  transparency by asking its parent control to paint our background.
            ///  This is not true transparency -- if there is another control between us
            ///  and our parent, we will not show the control in the middle.
            ///  This style only applies to subclasses of Control. It only works if
            ///  UserPaint is set, and the parent control is a Control.
            /// </summary>
            SupportsTransparentBackColor = 0x00000800,
        
            /// <summary>
            ///  If set, windows forms calls OnDoubleClick and raises the DoubleClick
            ///  event when the control is double clicked.
            ///  Regardless of whether it is set, the control may call OnDoubleClick
            ///  directly.
            ///  This style is ignored if StandardClick is not set.
            /// </summary>
            StandardDoubleClick = 0x00001000,
        
            /// <summary>
            ///  If true, WM_ERASEBKGND is ignored, and both OnPaintBackground and
            ///  OnPaint are called directly from WM_PAINT. This generally reduces
            ///  flicker, but can cause problems if other controls send WM_ERASEBKGND
            ///  messages to us. (This is sometimes done to achieve a pseudo-transparent
            ///  effect similar to ControlStyles.SupportsTransparentBackColor; for instance,
            ///  ToolBar with flat appearance does this).
            ///  This style only makes sense if UserPaint is true.
            /// </summary>
            AllPaintingInWmPaint = 0x00002000,
        
            /// <summary>
            ///  If true, the control keeps a copy of the text rather than going to the
            ///  hWnd for the text every time. This improves performance but makes it
            ///  difficult to keep the control and hWnd's text synchronized.
            ///  This style defaults to false.
            /// </summary>
            CacheText = 0x00004000,
        
            /// <summary>
            ///  If true, the OnNotifyMessage method will be called for every message
            ///  sent to the control's WndProc.
            ///  This style defaults to false.
            /// </summary>
            EnableNotifyMessage = 0x00008000,
        
            /// <summary>
            ///  If set, all control painting will be double buffered. You must also
            ///  set the UserPaint and AllPaintingInWmPaint style. Note: This is
            ///  obsolete, please
            ///  use OptimizedDoubleBuffer instead.
            /// </summary>
            [EditorBrowsable(EditorBrowsableState.Never)] // It is recommended that you use the DoubleBuffer property instead.
            DoubleBuffer = 0x00010000,
        
            /// <summary>
            ///  If set, all control painting will be double buffered.
            /// </summary>
            OptimizedDoubleBuffer = 0x00020000,
        
            /// <summary>
            ///  If this style is set, and there is a value in the control's Text property,
            ///  that value will be used to determine the control's default Active
            ///  Accessibility name and shortcut key. Otherwise, the text of the preceding
            ///  Label control will be used instead.
            ///
            ///  This style is set by default. Certain built-in control types such as
            ///  TextBox and ComboBox un-set this style, so that their current text will
            ///  not be used by Active Accessibility.
            /// </summary>
            UseTextForAccessibility = 0x00040000,
        
            /// <summary>
            ///  For certain UI-related color modes (Dark Mode/Light Mode), controls
            ///  can opt-in to automatically apply the appropriate theming. Especially
            ///  controls which are utilizing system-managed scrollbars can benefit
            ///  from this setting. Note that using this settings will cause some
            ///  win32 control theming renderers to become inactive for a specific theme.
            /// </summary>
            ApplyThemingImplicitly = 0x00080000
        }

        internal enum WINDOW_STYLE : uint
		{
			WS_OVERLAPPED = 0x00000000,
			WS_POPUP = 0x80000000,
			WS_CHILD = 0x40000000,
			WS_MINIMIZE = 0x20000000,
			WS_VISIBLE = 0x10000000,
			WS_DISABLED = 0x08000000,
			WS_CLIPSIBLINGS = 0x04000000,
			WS_CLIPCHILDREN = 0x02000000,
			WS_MAXIMIZE = 0x01000000,
			WS_CAPTION = 0x00C00000,
			WS_BORDER = 0x00800000,
			WS_DLGFRAME = 0x00400000,
			WS_VSCROLL = 0x00200000,
			WS_HSCROLL = 0x00100000,
			WS_SYSMENU = 0x00080000,
			WS_THICKFRAME = 0x00040000,
			WS_GROUP = 0x00020000,
			WS_TABSTOP = 0x00010000,
			WS_MINIMIZEBOX = 0x00020000,
			WS_MAXIMIZEBOX = 0x00010000,
			WS_TILED = 0x00000000,
			WS_ICONIC = 0x20000000,
			WS_SIZEBOX = 0x00040000,
			WS_TILEDWINDOW = 0x00CF0000,
			WS_OVERLAPPEDWINDOW = 0x00CF0000,
			WS_POPUPWINDOW = 0x80880000,
			WS_CHILDWINDOW = 0x40000000,
			WS_ACTIVECAPTION = 0x00000001,
		}

        internal enum WINDOW_EX_STYLE : uint
		{
			WS_EX_DLGMODALFRAME = 0x00000001,
			WS_EX_NOPARENTNOTIFY = 0x00000004,
			WS_EX_TOPMOST = 0x00000008,
			WS_EX_ACCEPTFILES = 0x00000010,
			WS_EX_TRANSPARENT = 0x00000020,
			WS_EX_MDICHILD = 0x00000040,
			WS_EX_TOOLWINDOW = 0x00000080,
			WS_EX_WINDOWEDGE = 0x00000100,
			WS_EX_CLIENTEDGE = 0x00000200,
			WS_EX_CONTEXTHELP = 0x00000400,
			WS_EX_RIGHT = 0x00001000,
			WS_EX_LEFT = 0x00000000,
			WS_EX_RTLREADING = 0x00002000,
			WS_EX_LTRREADING = 0x00000000,
			WS_EX_LEFTSCROLLBAR = 0x00004000,
			WS_EX_RIGHTSCROLLBAR = 0x00000000,
			WS_EX_CONTROLPARENT = 0x00010000,
			WS_EX_STATICEDGE = 0x00020000,
			WS_EX_APPWINDOW = 0x00040000,
			WS_EX_OVERLAPPEDWINDOW = 0x00000300,
			WS_EX_PALETTEWINDOW = 0x00000188,
			WS_EX_LAYERED = 0x00080000,
			WS_EX_NOINHERITLAYOUT = 0x00100000,
			WS_EX_NOREDIRECTIONBITMAP = 0x00200000,
			WS_EX_LAYOUTRTL = 0x00400000,
			WS_EX_COMPOSITED = 0x02000000,
			WS_EX_NOACTIVATE = 0x08000000,
		}

        internal enum ButtonID
        {
            None = 0,
            Up = 1,
            Down = 2
        }
        internal enum ModernControlButtonState
        {
            Normal,
            Disabled,
            Pressed,
            Hover,
            Focused
        }
        public Padding Margin
        {
            get
            {

                return margin;
            }
            set
            {
                if (margin != value)
                {
                    margin = value;
                }
            }
        }

        // Imported Functions
        // This is a copy of the SetStyle method from Control
        protected void SetStyle(ControlStyles flag, bool value)
        {
            // WARNING: if we ever add argument checking to "flag", we will need
            // to move private styles like Layered to State.
            _controlStyle = value ? _controlStyle | flag : _controlStyle & ~flag;
    
            // Removed because the dotnet4.8 version does not support this feature
            // // We need to special-treat ApplyThemingImplicitly, as it is not a real style,which we
            // // would hand down to Win32. It's important, that we capture what an inherited control
            // // wanted in terms of getting the respective dark mode theme applied automatically.
            // // Since the inherited control sets or clears this style implicitly in CreateParams
            // // (Which always runs _before_ its constructor code runs), and since base controls can
            // // reset those settings - the source of truth ultimately is the value which gets set
            // // for the first time a control sets or clears this style explicitly in CreateParams.
            // if ((flag & ControlStyles.ApplyThemingImplicitly) == ControlStyles.ApplyThemingImplicitly
            //     && !Parent?.DarkModeRequestState.HasValue)
            // {
            //     Parent?.DarkModeRequestState = value;
            // }
        }
        // This is a copy of the DeflateRect method from LayoutUtils
        public static Rectangle DeflateRect(Rectangle rect, Padding padding)
        {
            rect.X += padding.Left;
            rect.Y += padding.Top;
            rect.Width -= padding.Horizontal;
            rect.Height -= padding.Vertical;
            return rect;
        }
    
        


        // Imported Classes

        
        
        // TODO add a way to create an accessible object for the updown control
        // public class DomainUpDownAccessibleObject : ControlAccessibleObject
        // {
        //     private readonly UpDownBaseAccessibleObject _upDownBaseAccessibleObject;
    
        //     public DomainUpDownAccessibleObject(DomainUpDown owner) : base(owner)
        //     {
        //         _upDownBaseAccessibleObject = new(owner);
        //     }
    
        //     public override AccessibleRole Role => _upDownBaseAccessibleObject.Role;
    
        //     public override AccessibleObject? GetChild(int index) => _upDownBaseAccessibleObject.GetChild(index);
    
        //     public override int GetChildCount() => _upDownBaseAccessibleObject.GetChildCount();
    
        //     internal override int[] RuntimeId => _upDownBaseAccessibleObject.RuntimeId;
        // }

        // public new Size AutoScrollMargin
        // {
        //     get => base.AutoScrollMargin;
        //     set => base.AutoScrollMargin = value;
        // }

        // public new Size AutoScrollMinSize
        // {
        //     get => base.AutoScrollMinSize;
        //     set => base.AutoScrollMinSize = value;
        // }

        /// <summary>
        ///  Override to re-expose AutoSize.
        /// </summary>
        public bool AutoSize = false;

        /// <summary>
        ///  Gets or sets the background color for the
        ///  text box portion of the up-down control.
        /// </summary>
        public Color BackColor
        {
            get => _upDownEdit.BackColor;
            set
            {
                BackColor = value; // Don't remove this or you will break serialization.
                // TODO add a way to invalidate only the updown control
                Parent?.Invalidate();
            }
        }

        public Image BackgroundImage { get; set; } = null;

        public ImageLayout BackgroundImageLayout { get; set; } = ImageLayout.Tile;

        /// <summary>
        ///  Gets or sets the border style for the up-down control.
        /// </summary>
        public BorderStyle BorderStyle => _borderStyle;

        /// <summary>
        ///  Gets or sets a value indicating whether the text property is being
        ///  changed internally by its parent class.
        /// </summary>
        protected bool ChangingText { get; set; }

        public ContextMenuStrip ContextMenuStrip => _upDownEdit.ContextMenuStrip;

        // TODO add a way to create an accessible object for the updown control
        // protected AccessibleObject CreateAccessibilityInstance()
        //     => new UpDownBaseAccessibleObject(this);

        protected CreateParams CreateParams
        {
            get
            {
                SetStyle(ControlStyles.ApplyThemingImplicitly, true);

                CreateParams cp = CreateParams;

                cp.Style &= ~(int)WINDOW_STYLE.WS_BORDER;

                if (!Application.RenderWithVisualStyles)
                {
                    switch (_borderStyle)
                    {
                        case BorderStyle.Fixed3D:
                            cp.ExStyle |= (int)WINDOW_EX_STYLE.WS_EX_CLIENTEDGE;
                            break;
                        case BorderStyle.FixedSingle:
                            cp.Style |= (int)WINDOW_STYLE.WS_BORDER;
                            break;
                    }
                }

                return cp;
            }
        }

        /// <summary>
        ///  When <see langword="true"/>, the up/down buttons are laid out side by side (decrement on the
        ///  leading edge, increment on the trailing edge) rather than stacked. This provides a larger,
        ///  more accessible click target and is used when a modern <see cref="VisualStylesMode"/>
        ///  (<see cref="VisualStylesMode.Net11"/> or above) is in effect.
        /// </summary>
        // Not used in the dotnet4.8 version 
        // internal bool UseSideBySideButtons => EffectiveVisualStylesMode >= VisualStylesMode.Net11;

        /// <summary>
        ///  Deriving classes can override this to configure a default size for their control.
        ///  This is more efficient than setting the size in the control's constructor.
        /// </summary>
        protected Size DefaultSize => DefaultSizeFunc();
        private Size DefaultSizeFunc()
        {
            return new Size(DefaultControlWidth, PreferredHeight);
        }

        // Removed because unused
        // public DockPaddingEdges DockPadding { get; set; } = null;

        /// <summary>
        ///  Returns true if this control has focus.
        /// </summary>
        public bool Focused => _upDownEdit.Focused;

        /// <summary>
        ///  Indicates the foreground color for the control.
        /// </summary>
        public Color ForeColor
        {
            get => _upDownEdit.ForeColor;
            set
            {
                _upDownEdit.ForeColor = value;
            }
        }

        /// <summary>
        ///  Gets or sets a value indicating whether the user can use the UP ARROW and
        ///  DOWN ARROW keys to select values.
        /// </summary>
        public bool InterceptArrowKeys { get; set; } = true;

        private Size _maximumSize = new Size(0, 0);
        private Size _minimumSize = new Size(0, 0);
        public Size MaximumSize
        {
            get => _maximumSize;
            set => _maximumSize = new Size(value.Width, 0);
        }

        public Size MinimumSize
        {
            get => _minimumSize;
            set => _minimumSize = new Size(value.Width, 0);
        }

        /// <summary>
        ///  Gets the height of the up-down control.
        /// </summary>
        public int PreferredHeight
        {
            get
            {
                // if (!UseSideBySideButtons)
                // {
                    return GetClassicPreferredHeight();
                // }

                // Not used in the dotnet4.8 version
                // SystemVisualSettings settings = Application.SystemVisualSettings;

                // int preferredHeight = ModernControlVisualStyles.GetSingleLineTextBoxPreferredHeight(
                //     fontHeight: Font.Height,
                //     borderStyle: _borderStyle,
                //     focusBorderMetrics: settings.FocusBorderMetrics,
                //     textScaleFactor: settings.TextScaleFactor,
                //     deviceDpi: DeviceDpiInternal);

                // return preferredHeight;
            }
        }

        private int GetClassicPreferredHeight()
        {
            int height = FontHeight;

            // Adjust for the border style
            if (_borderStyle != BorderStyle.None)
            {
                height += SystemInformation.BorderSize.Height * 4 + 3;
            }
            else
            {
                height += 3;
            }

            return height;
        }

        /// <summary>
        ///  Gets or sets a value indicating whether the text may only be changed by
        ///  the use of the up or down buttons.
        /// </summary>
        public bool ReadOnly
        {
            get => _upDownEdit.ReadOnly;
            set => _upDownEdit.ReadOnly = value;
        }

        /// <summary>
        ///  Gets or sets the text displayed in the up-down control.
        /// </summary>
        public virtual string Text
        {
            get => _upDownEdit.Text;
            set
            {
                // The text changed event will at this point be triggered. After returning, the value of UserEdit will
                // reflect whether or not the current upDownEditbox text is in sync with any internally stored values.
                // If UserEdit is true, we must validate the text the user typed or set.

                _upDownEdit.Text = value;

                // Usually, the code in the Text changed event handler sets ChangingText back to false. If the text
                // hasn't actually changed though, the event handler never fires. ChangingText should always be false
                // on exit from this property.

                ChangingText = false;

                if (UserEdit)
                {
                    ValidateEditText();
                }
            }
        }

        /// <summary>
        ///  Gets or sets the alignment of the text in the up-down control.
        /// </summary>
        public HorizontalAlignment TextAlign
        {
            get => _upDownEdit.TextAlign;
            set
            {
                // Not used in the dotnet4.8 version
                // SourceGenerated.EnumValidator.Validate(value);

                _upDownEdit.TextAlign = value;
            }
        }

        // protected TextBox TextBox => _upDownEdit;

        /// <summary>
        ///  Gets or sets the alignment of the up and down buttons on the up-down control.
        /// </summary>
        public LeftRightAlignment UpDownAlign
        {
            get => _upDownAlign;
            set
            {
                // Not used in the dotnet4.8 version
                // SourceGenerated.EnumValidator.Validate(value);
                if (_upDownAlign != value)
                {
                    _upDownAlign = value;
                    PositionControls();
                    // TODO add a way to invalidate only the updown control
                    Parent?.Invalidate();
                }
            }
        }

        // TODO
        protected LogicalUpDownButtons UpDownButtonsInternal => _upDownButtons;

        /// <summary>
        ///  Gets or sets a value indicating whether a value has been entered by the user.
        /// </summary>
        protected bool UserEdit { get; set; }

        /// <summary>
        ///  When overridden in a derived class, handles the pressing of the down button
        ///  on the up-down control.
        /// </summary>
        public abstract void DownButton();

        // Not used in the dotnet4.8 version
        // internal Rectangle ApplyBoundsConstraints(int suggestedX, int suggestedY, int proposedWidth, int proposedHeight)
        // {
        //     int height = AutoSize
        //         ? PreferredHeight + Padding.Vertical
        //         : UseSideBySideButtons
        //             ? proposedHeight
        //             : PreferredHeight;

        //     return base.ApplyBoundsConstraints(suggestedX, suggestedY, proposedWidth, height);
        // }

        // TODO: Confirm
        // Not used in this object
        /// <summary>
        ///  When overridden in a derived class, handles rescaling of any magic numbers used in control painting.
        ///  For UpDown controls, scale the width of the up/down buttons.
        ///  Must call the base class method to get the current DPI values. This method is invoked only when
        ///  Application opts-in into the Per-monitor V2 support, targets .NETFX 4.7 and has
        ///  EnableDpiChangedMessageHandling config switch turned on.
        /// </summary>
        // protected void RescaleConstantsForDpi(int deviceDpiOld, int deviceDpiNew)
        // {

        //     base.RescaleConstantsForDpi(deviceDpiOld, deviceDpiNew);
        //     _defaultButtonsWidth = LogicalToDeviceUnits(DefaultButtonsWidth);
        //     _upDownButtons.Width = _defaultButtonsWidth;
        //     // Not used in the dotnet4.8 version
        //     // CommonProperties.xClearPreferredSizeCache(this);

        //     if (AutoSize)
        //     {
        //         Height = PreferredHeight;
        //     }

        //     PositionControls();
        // }

        /// <summary>
        ///  When overridden in a derived class, raises the Changed event.
        /// </summary>
        protected virtual void OnChanged(object source, EventArgs e)
        {
        }

        // TODO
        /// <inheritdoc/>
        // Not used in the dotnet4.8 version
        // protected void OnVisualStylesModeChanged(EventArgs e)
        // {
        //     bool usedModernMetrics = UseSideBySideButtons;
        //     int oldPreferredHeight = PreferredHeight;

        //     base.OnVisualStylesModeChanged(e);
        //     _focusIndicatorRenderer?.Synchronize(Focused, invalidate: false);
        //     CommonProperties.xClearPreferredSizeCache(this);

        //     bool usesModernMetrics = UseSideBySideButtons;
        //     bool heightStillAtClassicPreferred = Height == GetClassicPreferredHeight();

        //     if (AutoSize
        //         || (usedModernMetrics != usesModernMetrics
        //             && Height == oldPreferredHeight)
        //         || (usesModernMetrics && heightStillAtClassicPreferred))
        //     {
        //         Height = PreferredHeight;
        //     }

        //     PositionControls();

        //     if (IsHandleCreated)
        //     {
        //         Invalidate(true);
        //     }
        // }


        // TODO
        /// <summary>
        ///  Handles painting the buttons on the control.
        /// </summary>
        public virtual void OnPaint(PaintEventArgs e)
        {
            // base.OnPaint(e);
            // Not used in the dotnet4.8 version
            // if (UseSideBySideButtons)
            // {
            //     // In modern mode we draw a single frame around the whole control (edit and buttons); the
            //     // themed/classic single-textbox border below does not apply.
            //     DrawModernBorder(e);
            //     return;
            // }

            Rectangle editBounds = _upDownEdit.Bounds;
            Color backColor = BackColor;

            if (Application.RenderWithVisualStyles)
            {
                if (_borderStyle != BorderStyle.None)
                {
                    Rectangle bounds = Bounds;
                    Rectangle clipBounds = e.ClipRectangle;

                    // Draw a themed textbox-like border, which is what the spin control does
                    VisualStyleRenderer vsr = new VisualStyleRenderer(VisualStyleElement.TextBox.TextEdit.Normal);
                    int border = ThemedBorderWidth;
                    Rectangle clipLeft = new Rectangle(bounds.Left, bounds.Top, border, bounds.Height);
                    Rectangle clipTop = new Rectangle(bounds.Left, bounds.Top, bounds.Width, border);
                    Rectangle clipRight = new Rectangle(bounds.Right - border, bounds.Top, border, bounds.Height);
                    Rectangle clipBottom = new Rectangle(bounds.Left, bounds.Bottom - border, bounds.Width, border);
                    clipLeft.Intersect(clipBounds);
                    clipTop.Intersect(clipBounds);
                    clipRight.Intersect(clipBounds);
                    clipBottom.Intersect(clipBounds);

                    // Not used in the dotnet4.8 version
                    // using DeviceContextHdcScope hdc = new(e);
                    // vsr.DrawBackground(hdc, bounds, clipLeft, HWNDInternal);
                    // vsr.DrawBackground(hdc, bounds, clipTop, HWNDInternal);
                    // vsr.DrawBackground(hdc, bounds, clipRight, HWNDInternal);
                    // vsr.DrawBackground(hdc, bounds, clipBottom, HWNDInternal);

                    vsr.DrawBackground(e.Graphics, bounds, clipLeft);
                    vsr.DrawBackground(e.Graphics, bounds, clipTop);
                    vsr.DrawBackground(e.Graphics, bounds, clipRight);
                    vsr.DrawBackground(e.Graphics, bounds, clipBottom);

                    // Draw a rectangle around edit control with the background color.
                    Rectangle backRect = editBounds;
                    backRect.X--;
                    backRect.Y--;
                    backRect.Width += 2;
                    backRect.Height += 2;
                    // using CreatePenScope hpen = new(backColor);
                    // hdc.DrawRectangle(backRect, hpen);
                }
            }
            else
            {
                // Draw a rectangle around edit control with the background color.
                Rectangle backRect = editBounds;
                backRect.Inflate(1, 1);
                if (!Enabled)
                {
                    backRect.X--;
                    backRect.Y--;
                    backRect.Width++;
                    backRect.Height++;
                }

                int width = Enabled ? 2 : 1;

                backRect.Width++;
                backRect.Height++;
                // using DeviceContextHdcScope hdc = new(e);
                // using CreatePenScope hpen = new(backColor, width);
                // hdc.DrawRectangle(backRect, hpen);
            }

            if (!Enabled && BorderStyle != BorderStyle.None && !_upDownEdit.ShouldSerializeBackColor())
            {
                // Draws a grayed rectangle around the upDownEdit, since otherwise we will have a white
                // border around the upDownEdit, which is inconsistent with Windows' behavior
                // we only want to do this when BackColor is not serialized, since otherwise
                // we should display the BackColor instead of the usual grayed textbox.
                editBounds.Inflate(1, 1);
                // Not used in the dotnet4.8 version
                // ControlPaint.DrawBorderSimple(e, editBounds, SystemColors.Control);
            }
        }

        /// <summary>
        ///  Raises the <see cref="Control.KeyDown"/> event.
        /// </summary>
        protected internal virtual void OnTextBoxKeyDown(KeyEventArgs e)
        {
            OnKeyDown(e);
            if (InterceptArrowKeys)
            {
                // Intercept up arrow
                if (e.KeyData == Keys.Up)
                {
                    UpButton();
                    e.Handled = true;
                }

                // Intercept down arrow
                else if (e.KeyData == Keys.Down)
                {
                    DownButton();
                    e.Handled = true;
                }
            }

            // Perform text validation if ENTER is pressed
            if (e.KeyCode == Keys.Return && UserEdit)
            {
                ValidateEditText();
            }
        }

        // TODO: Confirm
        // Not relevant, the textbox can handle this
        /// <summary>
        ///  Raises the <see cref="Control.KeyPress"/> event.
        /// </summary>
        public virtual void OnTextBoxKeyPress(KeyPressEventArgs e)
        {
            _upDownEdit.OnKeyPress(e);
        }

        /// <summary>
        ///  Raises the <see cref="Control.LostFocus"/> event.
        /// </summary>
        protected internal virtual void OnTextBoxLostFocus(EventArgs e)
        {
            if (UserEdit)
            {
                ValidateEditText();
            }
        }

        // TODO make parent class handle this
        public virtual void OnTextBoxMouseWheel(MouseEventArgs e)
        {
            // Parent.OnMouseWheel(e);
        }

        public virtual void OnMouseLeave(EventArgs e)
        {
            // Parent.OnMouseLeave(e);
        }
        public virtual void OnMouseMove(EventArgs e)
        {
            // Parent.OnMouseMove(e);
        }

        public virtual void OnMouseDoubleClick(MouseEventArgs e)
        {
            // Parent.OnMouseDoubleClick(e);
        }

        public virtual void OnDoubleClick(MouseEventArgs e)
        {
            // Parent.OnDoubleClick(e);
        }

        public virtual void OnClick(MouseEventArgs e)
        {
            // Parent.PerformClick(e);
        }
        public virtual void Focus()
        {
            // _upDownEdit.Focus();
        }
        public virtual void OnMouseClick(MouseEventArgs e)
        {
            // Parent.OnMouseClick(e);
        }
        public virtual void OnKeyUp(KeyEventArgs e)
        {
            // Parent.OnKeyUp(e);
        }
        /// <summary>
        ///  Raises the <see cref="Control.Resize"/> event.
        /// </summary>
        public virtual void OnTextBoxResize(EventArgs e)
        {
            // Not used in the dotnet4.8 version
            // if (!UseSideBySideButtons || AutoSize)
            // {
                Height = PreferredHeight;
            // }

            PositionControls();
        }

        public virtual void OnLostFocus(EventArgs e)
        {
            OnTextBoxLostFocus(e);
        }
        /// <summary>
        ///  Raises the TextBoxTextChanged event.
        ///  event.
        /// </summary>
        protected internal virtual void OnTextBoxTextChanged(EventArgs e)
        {
            if (ChangingText)
            {
                Debug.Assert(!UserEdit, "OnTextBoxTextChanged() - UserEdit == true");
                ChangingText = false;
            }
            else
            {
                UserEdit = true;
            }

            // TODO Handle this
            // OnTextChanged(source, e);
            // OnChanged(source, EventArgs.Empty);
        }

        /// <summary>
        ///  Called from the UpDownButtons member. Provided for derived controls to have a finer way to handle the event.
        /// </summary>
        internal virtual void OnStartTimer()
        {
        }

        internal virtual void OnStopTimer()
        {
        }

        /// <summary>
        ///  Raises the <see cref="Control.OnMouseDown"/> event.
        /// </summary>
        protected internal void OnMouseDown(MouseEventArgs e)
        {
            if (e.Clicks == 2 && e.Button == MouseButtons.Left)
            {
                _doubleClickFired = true;
            }
        }

        /// <summary>
        ///  Raises the <see cref="Control.OnMouseUp"/> event.
        /// </summary>
        protected internal virtual void OnMouseUp(MouseEventArgs mevent)
        {
            if (mevent.Button == MouseButtons.Left)
            {
                // Not used in the dotnet4.8 version
                // if (PInvoke.WindowFromPoint(PointToScreen(mevent.Location)) == HWND && !ValidationCancelled)
                // {
                    if (!_doubleClickFired)
                    {
                        OnClick(mevent);
                        OnMouseClick(mevent);
                    }
                    else
                    {
                        _doubleClickFired = false;
                        OnDoubleClick(mevent);
                        OnMouseDoubleClick(mevent);
                    }
                // }

                _doubleClickFired = false;
            }
        }

        /// <summary>
        ///  Raises the <see cref="Control.OnMouseWheel"/> event.
        /// </summary>
        protected internal virtual void OnMouseWheel(MouseEventArgs e)
        {
            // if (e is HandledMouseEventArgs hme)
            // {
            //     if (hme.Handled)
            //     {
            //         return;
            //     }

            //     hme.Handled = true;
            // }

            // TODO: Handle shift and alt keys
            // if ((ModifierKeys & (Keys.Shift | Keys.Alt)) != 0 || MouseButtons != MouseButtons.None)
            // {
            //     // Do not scroll when Shift or Alt key is down, or when a mouse button is down.
            //     return;
            // }

            int wheelScrollLines = SystemInformation.MouseWheelScrollLines;
            if (wheelScrollLines == 0)
            {
                // Do not scroll when the user system setting is 0 lines per notch
                return;
            }

            // Not used in the dotnet4.8 version
            // Debug.Assert(_wheelDelta > -PInvoke.WHEEL_DELTA, "wheelDelta is too small");
            // Debug.Assert(_wheelDelta < PInvoke.WHEEL_DELTA, "wheelDelta is too big");
            _wheelDelta += e.Delta;

            float partialNotches;
            partialNotches = _wheelDelta / (float)WHEEL_DELTA;

            if (wheelScrollLines == -1)
            {
                wheelScrollLines = DefaultWheelScrollLinesPerPage;
            }

            // Evaluate number of bands to scroll
            int scrollBands = (int)(wheelScrollLines * partialNotches);

            if (scrollBands != 0)
            {
                int absScrollBands;
                if (scrollBands > 0)
                {
                    absScrollBands = scrollBands;
                    while (absScrollBands > 0)
                    {
                        UpButton();
                        absScrollBands--;
                    }
                    // Not used in the dotnet4.8 version
                    // _wheelDelta -= (int)(scrollBands * (PInvoke.WHEEL_DELTA / (float)wheelScrollLines));
                }
                else
                {
                    absScrollBands = -scrollBands;
                    while (absScrollBands > 0)
                    {
                        DownButton();
                        absScrollBands--;
                    }

                    // Not used in the dotnet4.8 version
                    // _wheelDelta -= (int)(scrollBands * (PInvoke.WHEEL_DELTA / (float)wheelScrollLines));
                }
            }
        }

        /// <summary>
        ///  Handle the layout event. The size of the upDownEdit control, and the
        ///  position of the UpDown control must be modified.
        /// </summary>
        protected void OnLayout(LayoutEventArgs e)
        {
            PositionControls();
        }

        /// <summary>
        ///  Raises the FontChanged event.
        /// </summary>
        protected void OnFontChanged(EventArgs e)
        {
            // Clear the font height cache
            FontHeight = -1;

            // UseSideBySideButtons is not used
            // if (!UseSideBySideButtons || AutoSize)
            // {
                Height = PreferredHeight;
            // }

            PositionControls();
        }

        /// <summary>
        ///  Handles UpDown events, which are generated by clicking on the updown
        ///  buttons in the child updown control.
        /// </summary>
        private void OnUpDown(UpDownEventArgs e)
        {
            // Modify the value
            if (e.ButtonID == (int)ButtonID.Up)
            {
                UpButton();
            }
            else if (e.ButtonID == (int)ButtonID.Down)
            {
                DownButton();
            }
        }

        /// <summary>
        ///  Calculates the size and position of the upDownEdit control and the updown buttons.
        /// </summary>
        private void PositionControls()
        {
            // Not used in the dotnet4.8 version
            // if (UseSideBySideButtons)
            // {
            //     PositionControlsModern();
            //     return;
            // }

            Rectangle upDownEditBounds = Rectangle.Empty;
            Rectangle upDownButtonsBounds = Rectangle.Empty;

            Rectangle clientArea = DeflateRect(
                new Rectangle(Point.Empty, ClientSize),
                Padding);

            bool themed = Application.RenderWithVisualStyles;
            BorderStyle borderStyle = BorderStyle;

            // Determine how much to squish in - Fixed3D and FixedSingle have 2PX border
            int borderWidth = (borderStyle == BorderStyle.None) ? 0 : 2;
            clientArea.Inflate(-borderWidth, -borderWidth);

            // Reposition and resize the upDownEdit control
            if (_upDownEdit != null)
            {
                upDownEditBounds = clientArea;
                upDownEditBounds.Size = new Size(clientArea.Width - _defaultButtonsWidth, clientArea.Height);
            }

            // Reposition and resize the updown buttons
            if (_upDownButtons != null)
            {
                int borderFixup = (themed) ? 1 : 2;

                if (borderStyle == BorderStyle.None)
                {
                    borderFixup = 0;
                }

                upDownButtonsBounds = new Rectangle(
                    clientArea.Right - _defaultButtonsWidth + borderFixup,
                    clientArea.Top - borderFixup,
                    _defaultButtonsWidth,
                    clientArea.Height + (borderFixup * 2));
            }

            // Right to left translation
            LeftRightAlignment updownAlign = UpDownAlign;
            // Only refers to numbers, so RTL matters not
            // updownAlign = RtlTranslateLeftRight(updownAlign);

            // Left/right updown align translation
            if (updownAlign == LeftRightAlignment.Left)
            {
                // If the buttons are aligned to the left, swap position of text box/buttons
                upDownButtonsBounds.X = clientArea.Left + (clientArea.Right - upDownButtonsBounds.Right);
                upDownEditBounds.X = clientArea.Left + (clientArea.Right - upDownEditBounds.Right);
            }

            // Apply locations
            if (_upDownEdit != null)
                _upDownEdit.Bounds = upDownEditBounds;

            if (_upDownButtons != null)
            {
                _upDownButtons.Bounds = upDownButtonsBounds;
                _upDownButtons.Invalidate();
            }
        }
        // Not used in the dotnet4.8 version
        // private int ModernContentInset
        //     // Match the per-border-style internal padding a modern TextBoxBase applies (see
        //     // ModernControlVisualStyles.GetFieldPadding): the border-padding component depends on the
        //     // border style rather than the flat 1px border stroke. This keeps the edit/button content
        //     // inset one pixel inside the frame for a Fixed3D border, aligning UpDownBase with the other
        //     // modern controls (Fixed3D = 2 + 2, FixedSingle = 1 + 2, None = 1 + 2).
        //     => LogicalToDeviceUnits(
        //         (_borderStyle switch
        //         {
        //             BorderStyle.Fixed3D => ModernControlVisualStyles.Fixed3DBorderPadding,
        //             BorderStyle.FixedSingle => ModernControlVisualStyles.FixedSingleBorderPadding,
        //             _ => ModernControlVisualStyles.NoBorderPadding,
        //         })
        //         + ModernControlVisualStyles.InternalChromeInset);

        internal int ModernButtonGroupSpacing
            => LogicalToDeviceUnits(ModernButtonGroupSpacingLogical);

        internal int GetModernButtonGroupWidth()
            => (_defaultButtonsWidth * 2) + ModernButtonGroupSpacing;

        internal int GetPreferredWidth(int textWidth, int height)
            // Not used in the dotnet4.8 version
            // => UseSideBySideButtons
            //     ? textWidth + (ModernContentInset * 2) + GetModernButtonGroupWidth()
            //     : SizeFromClientSizeInternal(new(textWidth, height)).Width + _upDownButtons.Width;
            // => textWidth  + GetModernButtonGroupWidth();
            => textWidth + _defaultButtonsWidth + 4;

        /// <summary>
        ///  Calculates the size and position of the upDownEdit control and the side-by-side updown buttons
        ///  when a modern <see cref="VisualStylesMode"/> is in effect. Both the edit and the buttons are
        ///  inset by <see cref="ModernContentInset"/> so they sit inside the frame drawn by
        ///  <see cref="OnPaint"/> and clear its rounded corners.
        /// </summary>
        private void PositionControlsModern()
        {
            Rectangle clientArea = DeflateRect(
                new Rectangle(Point.Empty, ClientSize),
                Padding);

            // Not used in the dotnet4.8 version
            // int pad = ModernContentInset;
            int pad = 0;
            int buttonsWidth = Math.Min(GetModernButtonGroupWidth(), Math.Max(0, clientArea.Width - (pad * 2)));

            Rectangle inner = clientArea;
            inner.Inflate(-pad, -pad);

            if (inner.Width < 0 || inner.Height < 0)
            {
                inner = new Rectangle(
                    x: Math.Min(pad, clientArea.Width),
                    y: Math.Min(pad, clientArea.Height),
                    width: 0,
                    height: 0);
            }

            Rectangle upDownEditBounds = inner;
            upDownEditBounds.Width = Math.Max(0, inner.Width - buttonsWidth);

            Rectangle upDownButtonsBounds = new Rectangle(
                x: inner.Right - buttonsWidth,
                y: inner.Top,
                width: buttonsWidth,
                height: inner.Height);

            // Only refers to numbers, so RTL matters not
            // Left/right updown align translation (also honors RTL).
            // if (RtlTranslateLeftRight(UpDownAlign) == LeftRightAlignment.Left)
            // {
                upDownButtonsBounds.X = clientArea.Left + (clientArea.Right - upDownButtonsBounds.Right);
                upDownEditBounds.X = clientArea.Left + (clientArea.Right - upDownEditBounds.Right);
            // }

            if (_upDownEdit != null)
                _upDownEdit.Bounds = upDownEditBounds;

            if (_upDownButtons != null)
            {
                _upDownButtons.Bounds = upDownButtonsBounds;
                _upDownButtons.Invalidate();
            }
        }

        /// <summary>
        ///  Draws the modern frame around the whole control (edit and side-by-side buttons) using the same
        ///  rounded/flat chrome a stand-alone modern TextBox paints in its non-client area. The corners are
        ///  filled with the parent's back color so the rounded frame blends against it.
        /// </summary>
        // Not used in the dotnet4.8 version
        // private void DrawModernBorder(PaintEventArgs e)
        // {
        //     Rectangle bounds = ClientRectangle;

        //     if (bounds.Width <= 0 || bounds.Height <= 0)
        //     {
        //         return;
        //     }

        //     int cornerRadius = LogicalToDeviceUnits(ModernControlVisualStyles.UpDownCornerRadius);
        //     int borderThickness = LogicalToDeviceUnits(ModernControlVisualStyles.BorderThickness);

        //     Color parentBackColor = Parent?.BackColor ?? BackColor;
        //     Color clientBackColor = BackColor;
        //     // Match TextBoxBase's lighter field stroke while retaining the up-down frame on all sides.
        //     Color adornerColor = Enabled
        //         ? ModernControlColorMath.GetFieldStrokeStrong(clientBackColor)
        //         : ModernControlColorMath.GetDisabledBorderColor();

        //     using var clientBackgroundBrush = clientBackColor.GetCachedSolidBrushScope();
        //     using var adornerPen = adornerColor.GetCachedPenScope(borderThickness);

        //     Rectangle deflatedBounds = bounds;
        //     deflatedBounds.Width -= 1;
        //     deflatedBounds.Height -= 1;

        //     Graphics graphics = e.Graphics;
        //     using GraphicsStateScope graphicsState = new(graphics);
        //     graphics.SmoothingMode = SmoothingMode.AntiAlias;

        //     // AddRoundedRectangle receives the bounding size of each corner arc, so one corner size plus
        //     // the border thickness is the minimum height that avoids overlapping curves.
        //     bool canRenderRoundedChrome = TextBoxBase.CanRenderVisualStylesRoundedChrome(
        //         deflatedBounds,
        //         cornerRadius,
        //         borderThickness);

        //     ParentBackgroundRenderer.Paint(this, graphics, bounds, parentBackColor);

        //     switch (_borderStyle)
        //     {
        //         case BorderStyle.None:
        //             graphics.FillRectangle(clientBackgroundBrush, deflatedBounds);
        //             break;

        //         case BorderStyle.FixedSingle:
        //             graphics.FillRectangle(clientBackgroundBrush, deflatedBounds);
        //             graphics.DrawRectangle(adornerPen, deflatedBounds);
        //             break;

        //         case BorderStyle.Fixed3D:
        //             if (canRenderRoundedChrome)
        //             {
        //                 using GraphicsPath bodyPath = new();
        //                 bodyPath.AddRoundedRectangle(deflatedBounds, new Size(cornerRadius, cornerRadius));
        //                 graphics.FillPath(clientBackgroundBrush, bodyPath);
        //                 graphics.DrawPath(adornerPen, bodyPath);

        //                 // The rounded chrome is clipped with a non-antialiased region; blend the resulting
        //                 // corner artifacts into the parent by tracing the parent color just outside the border.
        //                 ParentBackgroundRenderer.PaintRoundedBorderRegionMitigation(
        //                     this,
        //                     graphics,
        //                     deflatedBounds,
        //                     new Size(cornerRadius, cornerRadius),
        //                     borderThickness,
        //                     parentBackColor);
        //             }
        //             else
        //             {
        //                 graphics.FillRectangle(clientBackgroundBrush, deflatedBounds);
        //                 graphics.DrawRectangle(adornerPen, deflatedBounds);
        //             }

        //             break;
        //     }

        //     if (_borderStyle == BorderStyle.Fixed3D && canRenderRoundedChrome)
        //     {
        //         if (FocusIndicatorRenderer.FocusAmount > 0f)
        //         {
        //             // Fade the focus accent into the shared tapered edge instead of a rounded band.
        //             Color focusEdgeColor = FocusIndicatorRenderer.GetCurrentColor(adornerColor, ModernFocusColor);
        //             using GraphicsPath focusEdgePath = TextBoxBase.CreateVisualStylesBottomEdgePath(
        //                 deflatedBounds,
        //                 cornerRadius,
        //                 LogicalToDeviceUnits(ModernFocusEdgeThickness));
        //             using var focusEdgeBrush = focusEdgeColor.GetCachedSolidBrushScope();
        //             GraphicsState focusEdgeState = graphics.Save();
        //             graphics.SetClip(bounds, CombineMode.Replace);
        //             graphics.FillPath(focusEdgeBrush, focusEdgePath);
        //             graphics.Restore(focusEdgeState);
        //         }
        //     }
        //     else if (Focused && _borderStyle == BorderStyle.Fixed3D)
        //     {
        //         Color focusColor = ModernFocusColor;
        //         using var focusPen = focusColor.GetCachedPenScope(borderThickness);
        //         graphics.DrawLine(
        //             focusPen,
        //             deflatedBounds.Left,
        //             deflatedBounds.Bottom,
        //             deflatedBounds.Right,
        //             deflatedBounds.Bottom);
        //         graphics.DrawLine(
        //             focusPen,
        //             deflatedBounds.Left,
        //             deflatedBounds.Bottom - 1,
        //             deflatedBounds.Right,
        //             deflatedBounds.Bottom - 1);
        //     }
        // }

        // private AnimatedFocusIndicatorRenderer FocusIndicatorRenderer
        //     => _focusIndicatorRenderer ??= new(this, InvalidateModernFocusIndicator);

        // Not used in the dotnet4.8 version
        // private static Color ModernFocusColor
        //     => TextBoxBase.GetVisualStylesFocusColor(Application.SystemVisualSettings.HighContrastEnabled);

        // Not used in the dotnet4.8 version
        // private void SetModernFocusState(bool focused)
        // {
        //     if (!UseSideBySideButtons || _borderStyle != BorderStyle.Fixed3D)
        //     {
        //         return;
        //     }

        //     // Not used in the dotnet4.8 version
        //     // FocusIndicatorRenderer.SetFocused(
        //     //     focused,
        //     //     animate: SystemInformation.UIEffectsEnabled && !SystemInformation.HighContrast);
        // }

        // Not used in the dotnet4.8 version
        // private void InvalidateModernFocusIndicator()
        // {
        //     int focusBandHeight = LogicalToDeviceUnits(ModernFocusBandHeight);
        //     Rectangle focusBounds = ClientRectangle;
        //     focusBounds.Y = Math.Max(focusBounds.Top, focusBounds.Bottom - focusBandHeight);
        //     focusBounds.Height = Math.Min(focusBandHeight, focusBounds.Height);
        //     Invalidate(focusBounds);
        // }

        /// <summary>
        ///  Selects a range of text in the up-down control.
        /// </summary>
        public void Select(int start, int length)
            => _upDownEdit.Select(start, length);

        // Not used in the dotnet4.8 version
        /// <summary>
        ///  Create a new <see cref="MouseEventArgs"/> with the points translated from the <paramref name="child"/>
        ///  coordinates to this control's.
        /// </summary>
        // private MouseEventArgs TranslateMouseEvent(Control child, MouseEventArgs e)
        // {
        //     if (child != null && IsHandleCreated)
        //     {
        //         // Same control as PointToClient or PointToScreen, just
        //         // with two specific controls in mind.
        //         Point point = e.Location;
        //         point = WindowsFormsUtils.TranslatePoint(point, child, this);
        //         return new MouseEventArgs(e.Button, e.Clicks, point.X, point.Y, e.Delta);
        //     }

        //     return e;
        // }

        /// <summary>
        ///  When overridden in a derived class, handles the pressing of the up button on the up-down control.
        /// </summary>
        public abstract void UpButton();

        /// <summary>
        ///  When overridden in a derived class, updates the text displayed in the up-down control.
        /// </summary>
        protected abstract void UpdateEditText();

        private void UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs pref)
        {
            if (pref.Category == UserPreferenceCategory.Locale)
            {
                UpdateEditText();
            }
        }

        /// <summary>
        ///  When overridden in a derived class, validates the text displayed in the up-down control.
        /// </summary>
        protected virtual void ValidateEditText()
        {
        }

        // Not used in the dotnet4.8 version
        // protected void WndProc(ref Message m)
        // {
        //     switch (m.MsgInternal)
        //     {
        //         case PInvokeCore.WM_SETFOCUS:
        //             if (!HostedInWin32DialogManager)
        //             {
        //                 if (ActiveControl is null)
        //                 {
        //                     SetActiveControl(TextBox);
        //                 }
        //                 else
        //                 {
        //                     FocusActiveControlInternal();
        //                 }
        //             }
        //             else
        //             {
        //                 if (TextBox.CanFocus)
        //                 {
        //                     PInvoke.SetFocus(TextBox);
        //                 }

        //                 base.WndProc(ref m);
        //             }

        //             break;
        //         case PInvokeCore.WM_KILLFOCUS:
        //             DefWndProc(ref m);
        //             break;
        //         default:
        //             base.WndProc(ref m);
        //             break;
        //     }
        // }

        internal void SetToolTip(ToolTip toolTip)
        {
            if (toolTip is null)
            {
                return;
            }

            string caption = toolTip.GetToolTip(Parent);
            toolTip.SetToolTip(_upDownEdit, caption);
            toolTip.SetToolTip(_upDownButtons, caption);
        }

        internal void RemoveToolTip(ToolTip toolTip)
        {
            if (toolTip is null)
            {
                return;
            }

            string caption = toolTip.GetToolTip(Parent);
            toolTip.SetToolTip(_upDownEdit, caption);
            toolTip.SetToolTip(_upDownButtons, caption);
        }
        protected virtual void ParentChanged(Control parent)
        {
            parent.PerformLayout();
        }
    }
}