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
    /// Character creation form limited to the Common page and the Skills page
    /// (<see cref="UI.Skills.SkillsTabUserControl"/>).
    /// </summary>
    public sealed class CharacterCreateSkillsForm : CharacterCreate
    {
        private const string SkillsTabName = "tabSkills";

        public CharacterCreateSkillsForm(Character objCharacter) : base(objCharacter)
        {
            ShowInTaskbar = false;
            FormBorderStyle = FormBorderStyle.None;
            TabCharacterTabs.ControlAdded += OnCharacterTabAdded;
            // RemoveExtraCharacterTabs();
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
                for (int i = TabCharacterTabs.TabPages.Count - 1; i >= 0; --i)
                {
                    TabPage objPage = TabCharacterTabs.TabPages[i];
                    if (!IsKeptTab(objPage))
                    {
                        TabCharacterTabs.TabPages.RemoveAt(i);
                    }
                    else
                    {
                        TabCharacterTabs.SelectedTab = TabCharacterTabs.TabPages[i];
                    }
                }
            }
            finally
            {
                SkipUpdate = false;
            }
        }

        private static bool IsKeptTab(TabPage objPage)
        {
            return  objPage.Name == SkillsTabName;
        }
    }
}
