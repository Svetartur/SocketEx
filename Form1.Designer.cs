namespace SocketEx
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtResult = new TextBox();
            btnSend = new Button();
            btnSendRemote = new Button();
            txtRead = new TextBox();
            SuspendLayout();
            // 
            // txtResult
            // 
            txtResult.Location = new Point(12, 11);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.Size = new Size(756, 275);
            txtResult.TabIndex = 0;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(12, 292);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(756, 74);
            btnSend.TabIndex = 1;
            btnSend.Text = "Send Local";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // btnSendRemote
            // 
            btnSendRemote.Location = new Point(12, 372);
            btnSendRemote.Name = "btnSendRemote";
            btnSendRemote.Size = new Size(756, 66);
            btnSendRemote.TabIndex = 3;
            btnSendRemote.Text = "Send Remote";
            btnSendRemote.UseVisualStyleBackColor = true;
            btnSendRemote.Click += btnSendRemote_Click;
            // 
            // txtRead
            // 
            txtRead.Location = new Point(13, 449);
            txtRead.Name = "txtRead";
            txtRead.Size = new Size(742, 27);
            txtRead.TabIndex = 4;
            //txtRead.TextChanged += txtRead_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 489);
            Controls.Add(txtRead);
            Controls.Add(btnSendRemote);
            Controls.Add(btnSend);
            Controls.Add(txtResult);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtResult;
        private Button btnSend;
        private Button btnSendRemote;
        private TextBox txtRead;
    }
}
