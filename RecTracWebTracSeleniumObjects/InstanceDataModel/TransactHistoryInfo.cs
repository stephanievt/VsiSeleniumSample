using System;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class TransactHistoryInfo
    {
     
            public String TransactDate { get; set; }
            public string Description { get; set; }
            public string  Name { get; set; }
            public string  Fee { get; set; }
            public string Transaction { get; set; }

            public string Status { get; set; }

            public bool Equals(TransactHistoryInfo compareTo)
            {
                if (this.TransactDate != compareTo.TransactDate)
                {
                    return false;
                }

                if (this.Description != compareTo.Description)
                {
                    return false;
                }

                if (this.Fee != compareTo.Fee)
                {
                    return false;
                }

                if (this.Name != compareTo.Name)
                {
                    return false;
                }

                return true;
            }
        }
    }
