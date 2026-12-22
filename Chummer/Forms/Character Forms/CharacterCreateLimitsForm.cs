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
using System.Windows.Forms;

namespace Chummer
{
    /// <summary>
    /// Character creation form limited to the Common page and the Limits page
    /// (<see cref="UI.Shared.LimitTabUserControl"/>).
    /// </summary>
    public partial class CharacterCreateLimitsForm : CharacterCreate
    {
        private const string TabName = "tabLimits";

        // protected override bool ShowWithoutActivation => true;

        private bool allowvisible = false;

        protected override void SetVisibleCore(bool value)
        {
            if (!IsHandleCreated)
            {
                CreateHandle();
            }
            base.SetVisibleCore(allowvisible);
        }
    
        public override void AllowVisible()
        {
            allowvisible = true;
        }

        public CharacterCreateLimitsForm(Character objCharacter) : base(objCharacter)
        {
            // InitializeComponent();
            ShowInTaskbar = false;
            FormBorderStyle = FormBorderStyle.None;
            TabCharacterTabs.ControlAdded += OnCharacterTabAdded;
            RemoveExtraCharacterTabs();
        }

        private void OnCharacterTabAdded(object sender, ControlEventArgs e)
        {
            if (!(e.Control is TabPage objPage) || IsKeptTab(objPage) || IsDisposed || Disposing)
                return;

            // CharacterCreate inserts optional pages during load. Keep the header and drop the real controls.
            BeginInvoke(new Action(() =>
            {
                if (IsDisposed || Disposing || objPage.IsDisposed)
                    return;
                while (objPage.Controls.Count > 0)
                {
                    Control objControl = objPage.Controls[0];
                    objPage.Controls.RemoveAt(0);
                    objControl.Dispose();
                }
            }));
        }

        public void RemoveExtraCharacterTabs()
        {
            SkipUpdate = true;
            try
            {
                if (!CharacterObject.MagicianEnabled && !CharacterObject.AdeptEnabled)
                {
                    TabCharacterTabs.TabPages.RemoveByKey("tabMagician");
                }
                if (!CharacterObject.AdeptEnabled)
                {
                    TabCharacterTabs.TabPages.RemoveByKey("tabAdept");
                }
                if (!CharacterObject.TechnomancerEnabled)
                {
                    TabCharacterTabs.TabPages.RemoveByKey("tabTechnomancer");
                }
                if (!CharacterObject.AdvancedProgramsEnabled)
                {
                    TabCharacterTabs.TabPages.RemoveByKey("tabAdvancedPrograms");
                }
                if (!CharacterObject.CritterEnabled)
                {
                    TabCharacterTabs.TabPages.RemoveByKey("tabCritter");
                }
                if (!CharacterObject.InitiationEnabled)
                {
                    TabCharacterTabs.TabPages.RemoveByKey("tabInitiation");
                }
            }
            finally
            {
                SkipUpdate = false;
            }
        }

        private static bool IsKeptTab(TabPage objPage)
        {
            return  objPage.Name == TabName;
        }
    }
}
