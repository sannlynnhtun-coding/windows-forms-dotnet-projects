/* Programmed by    :   Rey Sean Adorio Cañeso
 * Address          :   28 I.B. Upper Calarian, Zamboanga City, Philippines
 * Cell No          :   +639154684127
 * 
 * Header.cs
*/
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.ComponentModel.Design.Serialization;
using System.Reflection;
using System.Drawing.Design;
using System.Runtime.InteropServices;

namespace HumanResourceManagementSystem.UserControls
{
    public partial class Header : UserControl
    {
        #region Objects/Variabels

        bool showBorder = false;

        #endregion

        #region Constructors

        public Header()
        {
            #region Initialize Header

            InitializeComponent();

            this.Dock = DockStyle.Top;
            this.BackgroundImage = HumanResourceManagementSystem.Properties.Resources.Header_Background1; //PhoneBook.Properties.Resources.Header_Background1;

            this.panMain.BackgroundImage = HumanResourceManagementSystem.Properties.Resources.Header_Main1;

            #endregion
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the title text (the upper text) of the control.
        /// </summary>
        [Browsable(true)]
        [DefaultValue("Title")]
        [Description("Indicates the title text (the upper text) of the header.")]
        public string Title
        {
            set
            {
                #region Set value

                this.lblTitle.Text = value;

                #endregion
            }
            get
            {
                #region Get value

                return this.lblTitle.Text;

                #endregion
            }
        }

        /// <summary>
        /// Gets or sets the description text (the lower text) of the control.
        /// </summary>
        [Browsable(true)]
        [DefaultValue("Description")]
        [Description("Indicates the description text (the lower text) of the header.")]
        public string Description
        {
            set
            {
                #region Set value

                this.lblDescription.Text = value;

                #endregion
            }
            get
            {
                #region Get value

                return this.lblDescription.Text;

                #endregion
            }
        }

        [Browsable(true)]
        [DefaultValue(false)]
        [Description("Determines whether the border line is displayed or not.")]
        public bool ShowBorder
        {
            set
            {
                #region Set value

                this.showBorder = value;

                #endregion
            }
            get
            {
                #region Get value

                return this.showBorder;

                #endregion
            }
        }

        [Browsable(false)]
        public Image MainImage
        {
            get
            {
                #region Get value

                return HumanResourceManagementSystem.Properties.Resources.Header_Main1;

                #endregion
            }
        }

        /*Overrides Header control properties*/
        [Browsable(true)]
        [DefaultValue(DockStyle.Top)]
        public override DockStyle Dock
        {
            get
            {
                #region Get value

                return base.Dock;

                #endregion
            }
            set
            {
                #region Set value

                base.Dock = value;

                #endregion
            }
        }

        [Browsable(true)]
        public override Color ForeColor
        {
            get
            {
                #region Get value

                return this.lblTitle.ForeColor;

                #endregion
            }
            set
            {
                #region Set value

                this.lblTitle.ForeColor = value;

                #endregion
            }
        }

        [Browsable(false)]
        public override System.Drawing.Image BackgroundImage
        {
            get
            {
                #region Get value

                return global::HumanResourceManagementSystem.Properties.Resources.Header_Background1;

                #endregion
            }
        }

        [Browsable(false)]
        public override System.Drawing.Color BackColor
        {
            get
            {
                #region Get value

                return Color.White;

                #endregion
            }
        }

        [Browsable(false)]
        public override System.Windows.Forms.ImageLayout BackgroundImageLayout
        {
            get
            {
                #region Get value

                return ImageLayout.Stretch;

                #endregion
            }
        }

        #endregion

        #region User's Defined Methods

        /// <summary>
        /// Sets the title and description text of the control.
        /// </summary>
        /// <param name = "title">The title text (upper text)of the control</param>
        /// <param name = "description">The description text (lower text) of the control</param>
        public void setText(string title, string description)
        {
            #region Configure this.lbl title

            this.lblTitle.Text = title;

            this.lblDescription.Text = description;

            #endregion
        }

        #endregion

        #region Events

        private void Header_Resize(object sender, EventArgs e)
        {
            #region Header Resize

            this.Size = new System.Drawing.Size(this.Width, 54);

            #endregion
        }

        private void panMain_Paint(object sender, PaintEventArgs e)
        {
            #region pan Main Paint

            if (showBorder)
            {
                e.Graphics.DrawLine(new System.Drawing.Pen(Color.DodgerBlue), 0, 0, this.Width - 1, 0);

                e.Graphics.DrawLine(new System.Drawing.Pen(Color.DodgerBlue), 0, 0, 0, this.Height);
            }

            #endregion
        }

        private void Header_Paint(object sender, PaintEventArgs e)
        {
            #region Header Paint

            if (showBorder)
            {
                e.Graphics.DrawLine(new System.Drawing.Pen(Color.DodgerBlue), 0, 0, this.Width - 1, 0);

                e.Graphics.DrawLine(
                    new System.Drawing.Pen(Color.DodgerBlue),
                    this.Width - 1,
                    0,
                    this.Width - 1,
                    this.Height);
            }

            #endregion
        }

        #endregion
    }
}
