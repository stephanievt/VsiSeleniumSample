using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    /// <summary>
    ///   <para> This class exposes the Update Fee processing prompt which is accessible from Update Fees in the Global Sales Cart.</para>
    ///   <para>
    ///     <img src="{ImageFolder}/Dialogs/UpdatePanelFeeProcessingPrompt.png" />
    ///   </para>
    /// </summary>
    /// <seealso cref="ModalPanel"/>
    public class UpdatePanelFeeProcessingPrompt : ModalPanel
    {

        By byFirstFeeAmount = By.XPath("//input[starts-with(@id, 'processingprompts_feesfeeamount')]");

        public UpdatePanelFeeProcessingPrompt(string dataAutoId, string title) : base(dataAutoId, title)
        {
        }

        /// <summary>
        /// Many tests create a single fee and then seek to access it on this screen. This and other FIRST methods act against only the first fee in the grid. This method sets the first fee amount.
        /// </summary>
        /// <param name="feeAmount">The fee amount.</param>
        public void SetFirstFeeAmount(string feeAmount)
        {
            
            Textbox feeTxt = new Textbox(byFirstFeeAmount);
            feeTxt.SetText(feeAmount);
        }

        public string FirstFeeValue
        {
            get
            {
                Textbox feeTxt = new Textbox(byFirstFeeAmount);
                return feeTxt.Value;
            }
        }

        public void ContinueClick()
        {
            By by = By.XPath(".//button[starts-with(@id, 'processingprompts_buttoncontinue')]");
            Button btn = new Button(this, by);
            btn.Click();
        }

        /// <summary>
        ///   <para>
        /// Gets an element object that corresponds to the FIRST Add checkbox in the fee grid. This element refers to the INPUT element on the page.
        /// This is particularly useful for determining things like if the element is enabled, checked... To click use <see cref="FirstAddCheckboxClick"/></para>
        /// </summary>
        /// <value>The first add CheckBox.</value>
        /// <seealso cref="SetFirstFeeAmount"/>
        public Element FirstAddCheckBox
        {
            get
            {
                By by = By.XPath(".//input[starts-with(@id, 'processingprompts_feescheckbox')]//parent::button");
                Element ele = new Element(this, by);
                return ele;
            }
        }

        /// <summary>
        /// This method performs a click on the first add checkbox in the fee grid. Unlike <see cref="FirstAddCheckBox"/> this method aims at the BUTTON parent to the input element to receive the click.
        /// </summary>
        public void FirstAddCheckboxClick()
        {
            By by = By.XPath(".//input[starts-with(@id, 'processingprompts_feescheckbox')]//parent::button");
            Element ele = new Element(by);
            ele.Click();
        }
    }
}
