using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class CrudandCloneItem
    {
        const int codeLength = 10;
        private string cloneCode;
        private bool pass = true; // default value
        

        public IUpdatePanel Panel { get; set; }
        public IModule Module { get; set; }
        public string Code { get; set; }

        /// <summary>
        /// The PASS property stores the test status for the ITEM instance in question. At the end of the test, when all ITEMS have been iterated, the over all pass state of the test will be determined by one or more failed items.
        /// </summary>
        /// <value>
        ///   <c>true</c> if pass; otherwise, <c>false</c>.</value>
        public bool Pass
        {
            get => pass;
            set
            {
                // Once set to FALSE cannot be set back to true. Any failure fails the entire item.
                if (value == false)
                {
                    pass = false;
                }

            }
        }


        public string Title { get; set; }

        public bool IsClonable => Actor.IsClonable;

        public IManagementActor Actor { get; set; }


        public CrudandCloneItem(string title, IUpdatePanel panel, IModule module, IManagementActor actor)
        {
            this.Title = title;
            Panel = panel;
            Module = module;
            Actor = actor;
        }
        public CrudandCloneItem() { }
        public void Navigate()
        {
            Actor.Navigate();
        }

        public void Add()
        {
            Code = "C" + Utilities.RandomString(codeLength);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            Actor.Add(Code);
        }

        public bool CheckExists()
        {
            bool isExists = Module.IsExists(Code);
            return isExists;

        }

        public bool CheckChange()
        {
            bool changePass = false;
            Module.DoPrimaryFilter(Code);
            Thread.Sleep(GenericConstantHelper.LongTimeout); // paint of the table needs time
            string changedValue = Module.GetChangedText();

            if (Module.DefaultCheckChangeBehavior)
            {
                if (changedValue == Code)
                {
                    changePass = true;
                }
            }

            else
            {
                if (changedValue == Module.DefaultChangedText)
                {
                    changePass = true;
                }

            }

            return changePass;
        }

        public bool CheckClone()
        {
            bool isPass = true;
            if (Actor.IsClonable)
            {
                cloneCode = Code + GenericConstantHelper.CloneSuffix;
                Module.DoPrimaryFilter(cloneCode);
                Thread.Sleep(GenericConstantHelper.MediumTimeout); //allow table paint
                if (!Module.IsExists(cloneCode))
                {
                    isPass = false;
                }

                string changedValue = Module.GetChangedText();
                if (changedValue != Code)
                {
                    isPass = false;
                }

            }
            return isPass;
        }

        public void Change()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout); // table paint needs time as well as recognizing selection of row
            Module.DoPrimaryFilter(Code);
            Module.DataGrid.SelectRow(1);
            Module.ChangeButtonClick();
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            // If not using the default change behavior use the default changed text instead of the code.
            if (!Module.DefaultCheckChangeBehavior)
            {
                Panel.SetChangeValue(Module.DefaultChangedText);
            } else
            {
                Panel.SetChangeValue(Code);
            }
            Panel.SaveButtonClick();

        }

        public void Clone()
        {

            Module.DoPrimaryFilter(Code);
            Actor.Clone(Code);

        }

        public void CloseActiveTab()
        {
            Module.CloseActiveTabEntire();
        }

        public void Delete()
        {
            Actor.Delete(Code);
        }

        public void CleanupClone()
        {
            Actor.Delete(cloneCode);

        }

    }
}
