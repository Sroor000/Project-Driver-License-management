using Acess_Data_Layer;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_Driver_License_management
{
    public partial class Frmtest : Form
    {
        public Frmtest()
        {
            InitializeComponent();
        }
        public Frmtest(int UserID)
        {
            InitializeComponent();
       
          
        

          
        }

       

        private void uS_Add_Update_UserData1_Load(object sender, EventArgs e)
        {

        }

        private async void button1_Click_1(object sender, EventArgs e)
        {try
    {
        // الكود بتاعك
        ClsPeople clsPeople = new ClsPeople();
        var en = await clsPeople.GetAllAsync();
                var enList = en.ToList();
                foreach (var item in enList)
                {
                    MessageBox.Show(item.FirstName);
                }

            }
    catch (Exception ex)
    {
     
        MessageBox.Show("حدث خطأ أثناء جلب البيانات:\n\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
        }
    }
}
