using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleSystemCode : ModuleCommon, IModule
    {
        private static readonly By byDescriptionColumn = By.XPath("//td[@data-property='sasystemcode_description']/div"); // get the div within the cell for the text
        private static readonly By byDataTable = By.XPath("//table[starts-with(@id, 'sasystemcodemain_datagrid')]");
        private static readonly By bySystemCodeFilter = By.XPath("//input[contains(@name,'filter_sasystemcode_recordcode')]");

        public Table DataGrid => new Table(byDataTable);

        public void DoPrimaryFilter(string value)
        {
            SetTypeFilter(DefaultDataValuesConstants.Instance.SystemCodeType);
            SetCodeFilter(value);
            DataGrid.SelectRow(1);

        }

        public void SetCodeFilter(string value)
        {
            Textbox txt = new Textbox(bySystemCodeFilter);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public void SetTypeFilter(string value)
        {
            SelectMulti typeElement = new SelectMulti("filter_sasystemcode_recordtype");
            typeElement.SelectItem(value);


        }

        public string GetDescription()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            Element ele = new Element(byDescriptionColumn);
            return ele.Text;
        }

        public string GetChangedText()
        {
            return GetDescription();
        }

        /// <summary>The CODE is not a unique return for System Code. This method assumed default Type. </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        ///   <c>true</c> if the specified code is exists; otherwise, <c>false</c>.</returns>
        public bool IsExists(string code)
        {
            return IsExists(DefaultDataValuesConstants.Instance.SystemCodeType, code);
        }

        public bool IsExists(string type, string code)
        {
            SetTypeFilter(type);
            SetCodeFilter(code);

            Thread.Sleep(GenericConstantHelper.LongTimeout * 2);

            Table table = new Table(byDataTable);
            foreach (Element row in table.Rows)
            {
                row.Highlight();
                //Get the columns for returned rows to seek an exact match
                By byColumnType = By.XPath("//td[@data-property='sasystemcode_recordtype']/div");
                By byColumnCode = By.XPath("//td[@data-property='sasystemcode_recordcode']/div");
                //ReadOnlyCollection<IWebElement> cols = row.FindElements(byColumnCode);
                Elements cols = new Elements(row, byColumnCode);

                foreach (Element col in cols) // loop through returned codes, get row, then child type for type
                {
                    Element colType = new Element(row, byColumnType);
                    if (col.Text.ToLower() == code.ToLower())
                    {
                        if (colType.Text == type)
                        {
                            table.SelectRow(1);
                            return true;
                        }
                    }
                }

            }

            return false;
        }


        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
    }
}
