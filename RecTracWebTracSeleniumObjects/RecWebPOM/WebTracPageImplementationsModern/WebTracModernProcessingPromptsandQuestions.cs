using System;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernProcessingPromptsandQuestions : IWebTracProcessingPromptsandQuestions
    {
        readonly By byWaiverSignee = By.XPath("//input[@id='processingprompts_waiversigneename']");


        public void IAgreeCheckboxClick()
        {
            By by = By.XPath("//input[@id='processingprompts_waivercheckbox']");
            Element ele = new Element(by);
            ele.Click();
        }

        public void CopyQuestionsClick()
        {
            By by = By.XPath("//button[starts-with(@id, 'processingprompts_questioncopytoggle')]");
            Button btn = new Button(by);
            btn.Click();
        }

        public string IssueMessageText
        {
            get
            {
                By by = By.XPath("//div[@id='webaddtocartissuescreen_message']/p");
                Element ele = new Element(by);
                return ele.Text;
            }
        }
        public string ErrorMessageText
        {
            get
            {
                By by = By.XPath("//div[@class='message error']/p");
                Element ele = new Element(by);
                return ele.Text;
            }
        }
        public bool WaiversDisplayed 
        {
            get 
            { 
                // get all h1's 
                By byH1 = By.TagName("h1");
                Elements eles = new Elements(byH1);
                foreach (Element ele in eles)
                {
                    if (ele.Text == "Waivers")
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        public void SelectSigningMethod(WaiverSigningMethod.WaiverSigngingMethod method)
        {
            By by = By.XPath("//button[starts-with(@id, 'processingprompts_waiversigneeoption')]");
            WebtracModernSelect sele = new WebtracModernSelect(by);
            string valueToSelect = GeneralHelpers.GetEnumDescription(method);
            sele.SelectItemByText(valueToSelect);

        }

        public void SetTypedNameOfAdultSignee(string name)
        {
            
            Textbox txt = new Textbox(byWaiverSignee);
            txt.SetText(name);
        }

        public string AdultSingeeValue
        {
            get
            {
                Textbox txt = new Textbox(byWaiverSignee);
                return txt.Value;
            }
        }

        public bool IsSigneeRequiredMessageDisplayed
        {
            get
            {
                try
                {
                    Textbox txt = new Textbox(byWaiverSignee);
                    Element validationMessage = txt.GetFollowingSibling("span");
                    if (validationMessage.Text == WebTracDomHelpers.WebTracRequiredFieldMessage)
                    {
                        return true;
                    }

                    return false;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        public void Sign()
        {
            Canvas canvas = new Canvas();
            canvas.WriteOnCanvas();
        }
        public void ContinueButtonClick()
        {
            By by;

            try
            {
                by = By.XPath("//button[@id='processingprompts_buttoncontinue']");
                Button btn = new Button(by);
                btn.Click();
            }
            catch (NoSuchElementException)
            {
                by = By.XPath("//button[@id='processingprompts_buttononeclicktofinish']");
                Button btn = new Button(by);
                btn.Click();

            }


        }

        public void ContinueInputClickByTitle()
        {
            By by = By.XPath("//input[@title='Continue']");
            Element ele = new Element(by);
            ele.Click();
        }

        public void SetValueWithCopy(Questions questions)
        {
            CopyQuestionsClick();

            SetSingleQuestionsValues(questions);

            ContinueButtonClick();
        }

        private void SetSingleQuestionsValues(Questions questions)
        {
            foreach (Question question in questions)
            {
                if (question.ElementEntryType != Question.EntryType.DropDown)
                {
                    By by = By.Id(question.QuestionIdForInput);

                    //Right now, we are only supporting textbox and textarea. In the future this will be
                    // built out based on the type of element that the input is
                    //string eleTag = ele.GetWebElement().TagName;

                    Textbox txt = new Textbox(by);
                    if (!String.IsNullOrEmpty(question.Answer))
                    {
                        txt.SetText(question.Answer);
                    }

                }


            }

        }

        public void YesClick()
        {
            By by = By.XPath("//button[@name='webaddtocartissuescreen_buttonyes']");
            Element ele = new Element(by);
            ele.Click();
        }

        public Questions Questions
        {
            get
            {

                By byLabelElements = By.XPath("//label[starts-with(@for, 'question')]");
                Questions wipQuestions = new Questions();
                Elements allLabels = new Elements(byLabelElements);

                foreach (var label in allLabels)
                {
                    label.Highlight();
                    Question currentQuestion = new Question();
                    currentQuestion.QuestionText = label.Text;

                    // OK the strategy for getting the input element with unknown tag is 
                    // to get the id from the label (in the FOR attribute) which is an internal id which matches the id of the 
                    // element
                    string questionId = label.GetWebElement().GetAttribute("for");
                    By byInputElement = By.Id(questionId);
                    currentQuestion.QuestionIdForInput = questionId;
                    Element inputElement = new Element(byInputElement);


                    string childTag = inputElement.GetWebElement().TagName;
                    switch (childTag)
                    {
                        //As we do other elements we will been to look more closely at this.
                        case "input":
                            currentQuestion.ElementEntryType = Question.EntryType.Textbox;
                            break;
                        case "select":
                            currentQuestion.ElementEntryType = Question.EntryType.DropDown;
                            break;
                        case "textarea":
                            currentQuestion.ElementEntryType = Question.EntryType.Textarea;
                            break;
                        default:
                            throw new ApplicationException("No valid entry type available.");
                    }
                    label.Lowlight();
                    wipQuestions.Add(currentQuestion);
                }

                return wipQuestions;
            }
        }
    }
}
