using System;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class AddToCartQuestionsPanel : ModalPanel
    {

        public AddToCartQuestionsPanel() : base(RectracDomStringConstants.NamelessDialogDataAutoId, "Questions", false, true)
        {
            
        }

        // Unused as of now, but tested. When you want to answer the questions for several items with the same
        // values but do not want to use or have copy answers checkbox.
        public void SetValueForNumberofItems(Questions questions, int numItems)
        {
            for (int i = 0; i < numItems; i++)
            {
                SetSingleQuestionsValues(questions);
                ContinueClick();
            }
        }


        //So this method answers the questions for all items which were in cart.
        public void SetValueWithCopy(Questions questions)
        {
            CopyAnswersClick();
            SetSingleQuestionsValues(questions);                    

            ContinueClick();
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

        public void ContinueClick()
        {
            By by = By.XPath(".//button[@title='Continue']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void CopyAnswersClick()
        {
            By by = By.XPath("//input[@name='processingprompts_questioncopytoggle']");
            Element hiddenCheck = new Element(by);
            Element actualBUtton = hiddenCheck.GetParentElement("button");
            actualBUtton.Click();
        }

        public Questions Questions { 
            get
            {
                
                By byLabelElements = By.XPath(".//label[starts-with(@for, 'question')]");
                Questions wipQuestions = new Questions();
                Elements allLabels = new Elements(this, byLabelElements);
                
                foreach (var label in allLabels)
                {
                    label.Highlight();
                    Question currentQuestion = new Question();
                    currentQuestion.QuestionText = label.Text;
                    // OK the strategy for getting the input element with unknown tag is 
                    // to get the id from the label (in the FOR attribute) which is an internal id which matches the id of the 
                    // element
                    string questionId = label.GetWebElement().GetAttribute("for");
                    currentQuestion.QuestionIdForInput = questionId;
                    By byInputElement = By.Id(questionId);
                    Element inputElement = new Element(this, byInputElement);


                    string childTag = inputElement.GetWebElement().TagName;
                    switch (childTag)
                    {
                        //As we do other elements we will been to look more closely at this and expand it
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
