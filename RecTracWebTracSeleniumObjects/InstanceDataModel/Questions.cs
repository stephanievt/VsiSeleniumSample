using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class Questions : IEnumerable<Question>
    {
        public List<Question> questions = new List<Question>();

        public void Add(Question question)
        {
            questions.Add(question);
        }

        public Question this[int i] => questions[i];

        public int Count => questions.Count;

        public IEnumerator<Question> GetEnumerator()
        {
            return questions.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public bool IsItemPresent(Question question)
        {
            foreach (Question _question in questions)
            {
                if (question.QuestionText == _question.QuestionText &&
                    question.ElementEntryType == _question.ElementEntryType)
                {
                    return true;
                }

            }

            return false;
        }

        public void Sort()
        {
            questions.Sort();
        }

        public bool Equals(Questions other)
        {
            if (this.Count != other.Count)
            {
                return false;
            }
            
            this.Sort();
            other.Sort();

            for (int i = 0; i < other.Count; i++)
            {
                if (!this[i].Equals(other[i])) return false;
            }
            return true;
        }

        // So questions are interesting in that the id for finding the object on the screen that matches the 
        // expected value is dynamic. In order to enter an answer, for example, we need to get the question id from the screen.
        // This method sets the id in the EXPECTED from the corresponding actual.
        // This method is called ON expected and actual is passed in.
        // At the same time, when the match is made, actual's answer value is matched as well.
        public void MatchExpectedActualProperties(Questions actualQuestions)
        {
            if (!Equals(actualQuestions))
            {
                throw new ApplicationException("Cannot match ids for questions collections that are not equal.");
            }

            foreach (Question actualQuestion in actualQuestions)
            {

                foreach (Question question in this)
                {
                    if (question.Equals(actualQuestion))
                    {
                        question.QuestionIdForInput = actualQuestion.QuestionIdForInput;
                        actualQuestion.Answer = question.Answer;
                    }
                }
                
            }
        }

    }
}
