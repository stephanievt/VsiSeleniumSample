using System;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    public class Table : Element
    {
        // ReSharper disable once NotAccessedField.Local
        private readonly By byRows = By.XPath(".//tr[contains(@class, 'ui-state-default')]");

        public Table(By finder) : base(finder)
        {
            this.finder = finder;
        }

        public Table(IWebElement table) : base(table)
        {
            if (table.TagName.ToLower() != "table")
            {
                throw new ApplicationException("A TABLE object must be of tag TABLE.");
            }
        }

        public Table(Element root, By finder) : base(root, finder)
        {
            
        }

        public Elements Rows
        {
            get
            {
                Elements rows = new Elements(this, byRows);
                return rows;

            }
        }

        public int RowCount
        {
            get { return Rows.Count; }
        }

        public bool IsSelected(int rowIndex)
        {
            Element row = Row(rowIndex);
            string classInfo = row.GetAttribute("class");
            if (classInfo.Contains("row-selected"))
            {
                return true;
            }
            return false;
        }

        public bool IsSelected(Element row)
        {
            string classInfo = row.GetAttribute("class");
            if (classInfo.Contains("row-selected"))
            {
                return true;
            }
            return false;
        }

        public void SelectRow(Element row)
        {
            if (!IsSelected(row))
            {
                By byCols = By.TagName("td");
                Elements cols = row.GetChildElements(byCols);
                cols.GetByIndex(1).Click();
            }
        }

        public void SelectRow(int rowIndex)
        {

            if (!IsSelected(rowIndex))
            {
                Thread.Sleep(GenericConstantHelper.MediumTimeout);
                if (BrowserWindow.GetInstance().Browser == Browsers.Firefox)
                {
                    By byCols = By.TagName("td");
                    Elements cols = Row(rowIndex).GetChildElements(byCols);
                    cols.GetByIndex(1).Click();
                }
                else
                {
                    Row(rowIndex).Click();
                }
            }
        }

        public void DeselectRow(int rowIndex)
        {
            if (IsSelected(rowIndex))
            {
                By byCols = By.TagName("td");
                Elements cols = Row(rowIndex).GetChildElements(byCols);
                cols.GetByIndex(1).Click();
            }

            
        }

        public Element Row(int rowIndex)
        {
            

            // ReSharper disable once LocalVariableHidesMember
            By byRows = By.TagName("tr");
            Elements rows = this.GetChildElements(byRows);
            Element row = rows.GetByIndex(rowIndex);
            return row;
        }

        /// <summary>The value is sought in the cells of the table found with the Selenium By object.</summary>
        /// <param name="byCellToSearch">
        ///   <para>
        /// A Selenium By object which specifies the finder for the CELL in the table. The By object for this cell is often some piece of
        /// the data-property element as with this example in the ticket management module --
        /// <font color="#ab5207">By.XPath("//td[@data-property='psticketmain_ticketcode']");
        /// </font></para>
        ///   <para>
        ///     <font color="#000000">Since RecTrac  pages are consistently rendered, this pattern (data-property identification of the cell) is reliable across data pages.</font>
        ///   </para>
        ///   <note type="tip">This method is best (and fastest) when the page's unique filter was applied before calling.<br /><para></para></note>
        ///   <para></para>
        /// </param>
        /// <param name="value">The value to seek in the cells returned by byCellToSearch.</param>
        /// <param name="startsWithPartial">Boolean for test the column STARTS WITH value (true) vs full equality of value (false)</param>
        /// <returns>
        ///   <c>If the item of the specified value is found in the cells, return TRUE else FALSE.</c>
        /// </returns>
        public bool IsItemExists(By byCellToSearch, string value, bool startsWithPartial = false)
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            bool wipExists = false;

            foreach (Element row in Rows)
            {
                try
                {
                    Elements cols = new Elements(row, byCellToSearch);

                    foreach (Element col in cols)
                    {
                        if (startsWithPartial)
                        {
                            if (col.Text.StartsWith(value))
                            {
                                
                                wipExists = true;
                                break;
                            }
                        }
                        else
                        {
                            if (col.Text.ToLower() == value.ToLower())
                            {
                                
                                wipExists = true;
                                break;
                            }
                        }
                    }
                    this.SelectRow(row); // this was formerly a col.click. But the click does not take into account the current state of the row. So changed to select row for desired row.
                    return wipExists;
                }
                catch
                {
                    return false;
                }

            }
            return false;
        }

        public string GetValueFromRowColumn(int rowIndex, string dataPropertyForColumn)
        {
            Element row = Row(rowIndex);
            By byColumn = By.XPath(".//td[@data-property='" + dataPropertyForColumn + "']");
            Element ele = new Element(row, byColumn);
            return ele.Text;
        }
    }
}
