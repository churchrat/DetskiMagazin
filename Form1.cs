using Supermarket.Controller;
using Supermarket.Model;
using System;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Windows.Forms;

namespace Supermarket
{
    public partial class Form1 : Form
    {
        Controller.ProductsController controller = new Controller.ProductsController();

        public Form1()
        {
            InitializeComponent();
            LoadTypes();
            LoadProducts();
        }

        private void LoadTypes()
        {
            DataTable types = controller.GetAllTypes();

            comboBoxType.DataSource = types;
            comboBoxType.DisplayMember = "TypeName";
            comboBoxType.ValueMember = "Id";
            comboBoxType.SelectedIndex = -1;
        }

        private void LoadProducts()
        {
            listBoxProducts.DisplayMember = "Name";
            listBoxProducts.ValueMember = "Id";
            listBoxProducts.DataSource = controller.GetAllProducts();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
<<<<<<< HEAD
            if (!ValidateFields())
            {
                return;
            }
            try
            {
                controller.AddProduct(textBoxName.Text, textBoxDesc.Text, decimal.Parse(textBoxPrice.Text), textBoxSize.Text, Convert.ToInt32(comboBoxGender.SelectedValue), Convert.ToInt32(comboBoxType.SelectedIndex));
            }
            catch (Exception ex)
            { 
                Console.WriteLine(ex.Message); 
            }
=======
            controller.AddProduct(textBoxName.Text, textBoxDesc.Text, decimal.Parse(textBoxPrice.Text), textBoxSize.Text, comboBoxGender.SelectedIndex, Convert.ToInt32(comboBoxType.SelectedValue));
>>>>>>> cc786bf2747b79d3320bb15bb08a783ac39f96bf
            LoadProducts();
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
<<<<<<< HEAD
            if (!ValidateFields())
            {
                return;
            }
            controller.UpdateProduct(Convert.ToInt32(listBoxProducts.SelectedValue), textBoxName.Text, textBoxDesc.Text, decimal.Parse(textBoxPrice.Text), textBoxSize.Text, Convert.ToInt32(comboBoxGender.SelectedValue), Convert.ToInt32(comboBoxType.SelectedIndex));
=======
            controller.UpdateProduct(Convert.ToInt32(listBoxProducts.SelectedValue), textBoxName.Text, textBoxDesc.Text, decimal.Parse(textBoxPrice.Text), textBoxSize.Text, comboBoxGender.SelectedIndex, Convert.ToInt32(comboBoxType.SelectedValue));
>>>>>>> cc786bf2747b79d3320bb15bb08a783ac39f96bf
            LoadProducts();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            controller.DeleteProduct(Convert.ToInt32(listBoxProducts.SelectedValue));
            LoadProducts();
        }

        private void comboBoxType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ListBoxProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxProducts.SelectedValue == null)
                return;

            if (!int.TryParse(listBoxProducts.SelectedValue.ToString(), out int id))
                return;

            DataTable products = controller.GetAllProducts();

            DataRow row = products.AsEnumerable().FirstOrDefault(r => r.Field<int>("Id") == id);

            if (row != null)
            {
                textBoxId.Text = row["Id"].ToString();
                textBoxName.Text = row.Field<string>("Name");
                textBoxDesc.Text = row.Field<string>("Desc");
                textBoxPrice.Text = row["Price"].ToString();
                textBoxSize.Text = row.Field<string>("Size");
                comboBoxGender.SelectedIndex = row.Field<string>("Gender") == "Момче" ? 0 : 1;
                comboBoxType.SelectedValue = row["TypeId"];
            }
        }
<<<<<<< HEAD

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxId.Text = null;
            textBoxName.Text = null;
            textBoxDesc.Text = null;
            textBoxPrice.Text = null;
            textBoxSize.Text = null;
            comboBoxGender.SelectedIndex = 0;
            comboBoxType.SelectedIndex = 0;
        }
        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Моля, въведете име на дрехата!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBoxDesc.Text))
            {
                MessageBox.Show("Моля, въведете описание на продукта!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxDesc.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBoxPrice.Text))
            {
                MessageBox.Show("Моля, въведете цена!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPrice.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBoxSize.Text))
            {
                MessageBox.Show("Моля, въведете размер!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxSize.Focus();
                return false;
            }
            if (comboBoxGender.SelectedIndex == -1)
            {
                MessageBox.Show("Моля, изберете пол/вид от списъка!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxGender.DroppedDown = true;
                return false;
            }
            if (comboBoxType.SelectedIndex == -1)
            {
                MessageBox.Show("Моля, изберете категория продукт от списъка!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxType.DroppedDown = true;
                return false;
            }
            return true;
        }

=======
>>>>>>> cc786bf2747b79d3320bb15bb08a783ac39f96bf
    }
}