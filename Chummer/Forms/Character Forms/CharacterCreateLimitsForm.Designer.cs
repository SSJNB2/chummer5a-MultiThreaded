namespace Chummer
{
    public partial class CharacterCreateLimitsForm : CharacterCreate
    {
        // private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        protected override void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.tabCharacterTabs = new System.Windows.Forms.TabControl();
            this.tabCommon = new System.Windows.Forms.TabPage();
            this.tabSkills = new System.Windows.Forms.TabPage();
            this.tabLimits = new System.Windows.Forms.TabPage();
            this.lmtControl = new Chummer.UI.Shared.LimitTabUserControl();
            this.tabMartialArts = new System.Windows.Forms.TabPage();
            this.tabMagician = new System.Windows.Forms.TabPage();
            this.tabAdept = new System.Windows.Forms.TabPage();
            this.tabTechnomancer = new System.Windows.Forms.TabPage();
            this.tabAdvancedPrograms = new System.Windows.Forms.TabPage();
            this.tabCritter = new System.Windows.Forms.TabPage();
            this.tabInitiation = new System.Windows.Forms.TabPage();
            this.tabCyberware = new System.Windows.Forms.TabPage();
            this.tabStreetGear = new System.Windows.Forms.TabPage();
            this.tabVehicles = new System.Windows.Forms.TabPage();
            this.tabCharacterInfo = new System.Windows.Forms.TabPage();
            this.tabRelationships = new System.Windows.Forms.TabPage();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.tabCharacterTabs.SuspendLayout();
            this.tabLimits.SuspendLayout();
            this.SuspendLayout();
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Name = "splitMain";
            this.splitMain.Panel1.Controls.Add(this.tabCharacterTabs);
            this.splitMain.Panel1MinSize = 849;
            this.splitMain.Size = new System.Drawing.Size(1264, 657);
            this.splitMain.SplitterDistance = 985;
            this.tabCommon.Name = "tabCommon";
            this.tabCommon.Tag = "Tab_Common";
            this.tabCommon.Text = "Common";
            this.tabSkills.Name = "tabSkills";
            this.tabSkills.Tag = "Tab_Skills";
            this.tabSkills.Text = "Skills";
            this.tabLimits.Controls.Add(this.lmtControl);
            this.tabLimits.Name = "tabLimits";
            this.tabLimits.Tag = "Tab_Limits";
            this.tabLimits.Text = "Limits";
            this.lmtControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lmtControl.Name = "lmtControl";
            this.tabMartialArts.Name = "tabMartialArts";
            this.tabMartialArts.Tag = "Tab_MartialArts";
            this.tabMartialArts.Text = "Martial Arts";
            this.tabMagician.Name = "tabMagician";
            this.tabMagician.Tag = "Tab_Magician";
            this.tabMagician.Text = "Spells & Spirits";
            this.tabAdept.Name = "tabAdept";
            this.tabAdept.Tag = "Tab_Adept";
            this.tabAdept.Text = "Adept Powers";
            this.tabTechnomancer.Name = "tabTechnomancer";
            this.tabTechnomancer.Tag = "Tab_Technomancer";
            this.tabTechnomancer.Text = "Sprites & Complex Forms";
            this.tabAdvancedPrograms.Name = "tabAdvancedPrograms";
            this.tabAdvancedPrograms.Tag = "Tab_AdvancedPrograms";
            this.tabAdvancedPrograms.Text = "Advanced Programs";
            this.tabCritter.Name = "tabCritter";
            this.tabCritter.Tag = "Tab_Critter";
            this.tabCritter.Text = "Critter Powers";
            this.tabInitiation.Name = "tabInitiation";
            this.tabInitiation.Tag = "Tab_Initiation";
            this.tabInitiation.Text = "Initiation & Submersion";
            this.tabCyberware.Name = "tabCyberware";
            this.tabCyberware.Tag = "Tab_Cyberware";
            this.tabCyberware.Text = "Cyberware & Bioware";
            this.tabStreetGear.Name = "tabStreetGear";
            this.tabStreetGear.Tag = "Tab_StreetGear";
            this.tabStreetGear.Text = "Street Gear";
            this.tabVehicles.Name = "tabVehicles";
            this.tabVehicles.Tag = "Tab_Vehicles";
            this.tabVehicles.Text = "Vehicles & Drones";
            this.tabCharacterInfo.Name = "tabCharacterInfo";
            this.tabCharacterInfo.Tag = "Tab_CharacterInfo";
            this.tabCharacterInfo.Text = "Character Info";
            this.tabRelationships.Name = "tabRelationships";
            this.tabRelationships.Tag = "String_Relationships";
            this.tabRelationships.Text = "Relationships";
            this.tabCharacterTabs.Controls.Add(this.tabCommon);
            this.tabCharacterTabs.Controls.Add(this.tabSkills);
            this.tabCharacterTabs.Controls.Add(this.tabLimits);
            this.tabCharacterTabs.Controls.Add(this.tabMartialArts);
            this.tabCharacterTabs.Controls.Add(this.tabMagician);
            this.tabCharacterTabs.Controls.Add(this.tabAdept);
            this.tabCharacterTabs.Controls.Add(this.tabTechnomancer);
            this.tabCharacterTabs.Controls.Add(this.tabAdvancedPrograms);
            this.tabCharacterTabs.Controls.Add(this.tabCritter);
            this.tabCharacterTabs.Controls.Add(this.tabInitiation);
            this.tabCharacterTabs.Controls.Add(this.tabCyberware);
            this.tabCharacterTabs.Controls.Add(this.tabStreetGear);
            this.tabCharacterTabs.Controls.Add(this.tabVehicles);
            this.tabCharacterTabs.Controls.Add(this.tabCharacterInfo);
            this.tabCharacterTabs.Controls.Add(this.tabRelationships);
            this.tabCharacterTabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabCharacterTabs.Name = "tabCharacterTabs";
            this.tabCharacterTabs.SelectedTab = this.tabLimits;
            this.tabCharacterTabs.SelectedIndexChanged += new System.EventHandler(this.OnTabsIndexChanged);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.splitMain);
            this.Name = "CharacterCreate";
            this.Text = "Chummer - Create New Character";
            this.Activated += new System.EventHandler(this.CharacterCreate_Activated);
            this.Deactivate += new System.EventHandler(this.CharacterCreate_Deactivate);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CharacterCreate_FormClosing);
            this.Load += new System.EventHandler(this.CharacterCreate_Load);
            this.splitMain.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.tabLimits.ResumeLayout(false);
            this.tabCharacterTabs.ResumeLayout(false);
            this.ResumeLayout(false);
            return;
        }
    }
}