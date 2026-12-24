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
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chummer
{
    /// <summary>
    /// Character creation window for every page except Common and Skills.
    /// </summary>
    public partial class CharacterCreateLimitsForm : CharacterCreate
    {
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
            FormClosed += (s, e) =>
            {
                UnbindPasteStatus();
                try
                {
                    UnbindGear();
                    UnbindMartialArts();
                    UnbindCharacterProperties();
                    UnbindCharacterSettings();
                    UnbindSpirits();
                    UnbindSpells();
                    UnbindComplexForms();
                    UnbindInitiation();
                    UnbindAIPrograms();
                    UnbindCritterPowers();
                    UnbindLifestyles();
                    UnbindContacts();
                    UnbindArmor();
                    UnbindCyberware();
                    UnbindWeapons();
                    UnbindVehicles();
                    UnbindDrugs();
                }
                catch (ObjectDisposedException)
                {
                    // The main window already disposed the character, and its subscriptions went with it
                }
            };
        }

        protected void UnbindGear()
        {
            CharacterObject.Gear.BeforeClearCollectionChangedAsync -= GearBeforeClearCollectionChanged;
            CharacterObject.Gear.CollectionChangedAsync -= GearCollectionChanged;
            CharacterObject.GearLocations.CollectionChangedAsync -= GearLocationCollectionChanged;
            _ = RefreshGearsClearBindings(treGear, CancellationToken.None);
        }

        protected void UnbindMartialArts()
        {
            CharacterObject.MartialArts.BeforeClearCollectionChangedAsync -= MartialArtBeforeClearCollectionChanged;
            CharacterObject.MartialArts.CollectionChangedAsync -= MartialArtCollectionChanged;
            // Each martial art also holds a techniques handler tagged with this window's tree
            _ = CharacterObject.MartialArts.ForEachWithSideEffectsAsync(
                (objMartialArt, t) => objMartialArt.Techniques.RemoveTaggedAsyncCollectionChangedAsync(treMartialArts, t));
        }

        protected void UnbindPasteStatus()
        {
            GlobalSettings.ClipboardChangedAsync -= DoRefreshPasteStatus;
        }

        protected void UnbindCharacterProperties()
        {
            CharacterObject.MultiplePropertiesChangedAsync -= OnLimitsWindowPropertyChanged;
        }

        protected void UnbindCharacterSettings()
        {
            CharacterObject.SettingsMultiplePropertiesChangedAsync -= OnCharacterSettingsPropertyChanged;
        }

        protected void UnbindSpirits()
        {
            CharacterObject.Spirits.BeforeClearCollectionChangedAsync -= SpiritBeforeClearCollectionChanged;
            CharacterObject.Spirits.CollectionChangedAsync -= SpiritCollectionChanged;
            _ = RefreshSpiritsClearBindings(treSpirits, treSprites, CancellationToken.None);
        }

        protected void UnbindSpells()
        {
            CharacterObject.Spells.CollectionChangedAsync -= SpellCollectionChanged;
        }

        protected void UnbindComplexForms()
        {
            CharacterObject.ComplexForms.CollectionChangedAsync -= ComplexFormCollectionChanged;
        }

        protected void UnbindInitiation()
        {
            CharacterObject.Arts.CollectionChangedAsync -= ArtCollectionChanged;
            CharacterObject.Enhancements.CollectionChangedAsync -= EnhancementCollectionChanged;
            CharacterObject.Metamagics.CollectionChangedAsync -= MetamagicCollectionChanged;
            CharacterObject.InitiationGrades.CollectionChangedAsync -= InitiationGradeCollectionChanged;
            CharacterObject.Powers.ListChangedAsync -= PowersListChanged;
            CharacterObject.Powers.BeforeRemoveAsync -= PowersBeforeRemove;
        }

        protected void UnbindAIPrograms()
        {
            CharacterObject.AIPrograms.CollectionChangedAsync -= AIProgramCollectionChanged;
        }

        protected void UnbindCritterPowers()
        {
            CharacterObject.CritterPowers.CollectionChangedAsync -= CritterPowerCollectionChanged;
        }

        protected void UnbindLifestyles()
        {
            CharacterObject.Lifestyles.CollectionChangedAsync -= LifestylesCollectionChanged;
        }

        protected void UnbindContacts()
        {
            CharacterObject.Contacts.BeforeClearCollectionChangedAsync -= ContactBeforeClearCollectionChanged;
            CharacterObject.Contacts.CollectionChangedAsync -= ContactCollectionChanged;
            _ = RefreshContactsClearBindings(treContacts, CancellationToken.None);
        }

        protected void UnbindArmor()
        {
            CharacterObject.Armor.BeforeClearCollectionChangedAsync -= ArmorBeforeClearCollectionChanged;
            CharacterObject.Armor.CollectionChangedAsync -= ArmorCollectionChanged;
            CharacterObject.ArmorLocations.CollectionChangedAsync -= ArmorLocationCollectionChanged;
            _ = RefreshArmorClearBindings(treArmor, CancellationToken.None);
        }

        protected void UnbindCyberware()
        {
            CharacterObject.Cyberware.BeforeClearCollectionChangedAsync -= CyberwareBeforeClearCollectionChanged;
            CharacterObject.Cyberware.CollectionChangedAsync -= CyberwareCollectionChanged;
            _ = RefreshCyberwareClearBindings(treCyberware, CancellationToken.None);
        }

        protected void UnbindWeapons()
        {
            CharacterObject.Weapons.BeforeClearCollectionChangedAsync -= WeaponBeforeClearCollectionChanged;
            CharacterObject.Weapons.CollectionChangedAsync -= WeaponCollectionChanged;
            CharacterObject.WeaponLocations.CollectionChangedAsync -= WeaponLocationCollectionChanged;
            _ = RefreshWeaponsClearBindings(treWeapons, CancellationToken.None);
        }

        protected void UnbindVehicles()
        {
            CharacterObject.Vehicles.BeforeClearCollectionChangedAsync -= VehicleBeforeClearCollectionChanged;
            CharacterObject.Vehicles.CollectionChangedAsync -= VehicleCollectionChanged;
            CharacterObject.VehicleLocations.CollectionChangedAsync -= VehicleLocationCollectionChanged;
            _ = RefreshVehiclesClearBindings(treVehicles, CancellationToken.None);
        }

        protected void UnbindDrugs()
        {
            CharacterObject.Drugs.CollectionChangedAsync -= DrugCollectionChanged;
        }

        /// <summary>
        /// Whether both windows are filled, so that a change here is an edit and not part of loading.
        /// </summary>
        private bool CanForwardToMainWindow => IsFinishedInitializing && MainWindow?.IsFinishedInitializing == true;

        /// <summary>
        /// The main window owns saving, so it has to know about unsaved changes made here.
        /// </summary>
        public override Task SetDirty(bool blnValue, CancellationToken token = default)
        {
            if (token.IsCancellationRequested)
                return Task.FromCanceled(token);
            CharacterCreate frmMain = MainWindow;
            if (!CanForwardToMainWindow || frmMain == null)
                return Task.CompletedTask;
            try
            {
                // Posted, so that this thread never waits for the main thread
                frmMain.BeginInvoke((Action)(() => Utils.RunInEmptyExecutionContext((Action)(async () =>
                {
                    try
                    {
                        await frmMain.SetDirty(blnValue).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException)
                    {
                        //swallow this
                    }
                }))));
            }
            catch (InvalidOperationException)
            {
                // The main window is closing
            }
            return Task.CompletedTask;
        }

        /// <summary>
        /// The main window recalculates the character for every window.
        /// </summary>
        public override void RequestCharacterUpdate(CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            if (CanForwardToMainWindow)
                MainWindow.RequestCharacterUpdate();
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
            // Common and Skills have their own windows. Every other page is shown here.
            return objPage.Name != "tabCommon" && objPage.Name != "tabSkills";
        }
    }
}
