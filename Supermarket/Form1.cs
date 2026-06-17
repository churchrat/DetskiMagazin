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
            controller.AddProduct(textBoxName.Text, textBoxDesc.Text, decimal.Parse(textBoxPrice.Text), textBoxSize.Text, comboBoxGender.SelectedIndex, Convert.ToInt32(comboBoxType.SelectedValue));
            LoadProducts();
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            controller.UpdateProduct(Convert.ToInt32(listBoxProducts.SelectedValue), textBoxName.Text, textBoxDesc.Text, decimal.Parse(textBoxPrice.Text), textBoxSize.Text, comboBoxGender.SelectedIndex, Convert.ToInt32(comboBoxType.SelectedValue));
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
    }
}