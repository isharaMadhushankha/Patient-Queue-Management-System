using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Patient_Queue_Management_System
{
    public partial class Form1 : Form
    {
        private List<Patient> patientList = new List<Patient>();

        public Form1()
        {
            InitializeComponent();
        }

        public class Patient
        {
            public string Name { get; set; }
            public string Priority { get; set; }
            public DateTime TimeAdded { get; set; }
            public int PriorityValue { get; set; }

            public override string ToString()
            {
                return $"{Name} - {Priority} ({TimeAdded.ToString("hh:mm:ss tt")})"; 
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (cmbPriority.Items.Count == 0)
            {
                cmbPriority.Items.AddRange(new object[] { "Emergency", "Urgent", "Normal" }); 
            }
        }

        private void btnAddToQueue_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtQueuePatientName.Text) || cmbPriority.SelectedItem == null)
            {
                MessageBox.Show("Please enter Patient Name and select Priority Level.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = txtQueuePatientName.Text;
            string priority = cmbPriority.SelectedItem.ToString();
            int pValue = priority == "Emergency" ? 1 : priority == "Urgent" ? 2 : 3; 

            Patient newPatient = new Patient
            {
                Name = name,
                Priority = priority,
                TimeAdded = DateTime.Now,
                PriorityValue = pValue
            };

            patientList.Add(newPatient);
            patientList = patientList.OrderBy(p => p.PriorityValue).ThenBy(p => p.TimeAdded).ToList(); 

            UpdateListBox();

            txtQueuePatientName.Text = "";
            cmbPriority.SelectedIndex = -1;
        }

        private void UpdateListBox()
        {
            lstQueue.Items.Clear();
            foreach (var patient in patientList)
            {
                lstQueue.Items.Add(patient.ToString()); 
            }
        }

        private void btnCallNext_Click(object sender, EventArgs e)
        {
            if (patientList.Count == 0)
            {
                MessageBox.Show("The patient queue is currently empty.", "Queue Empty", MessageBoxButtons.OK, MessageBoxIcon.Information); 
                return;
            }

            Patient nextPatient = patientList[0]; 
            patientList.RemoveAt(0); 

            UpdateListBox();

            lblNowServing.Text = $"Now Serving: {nextPatient.Name}";
        }

        private void btnResetInputs_Click(object sender, EventArgs e)
        {
            txtQueuePatientName.Text = ""; 
            cmbPriority.SelectedIndex = -1; 
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e) { }
        private void cmbPriority_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lstQueue_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lblNowServing_Click(object sender, EventArgs e) { }
    }
}