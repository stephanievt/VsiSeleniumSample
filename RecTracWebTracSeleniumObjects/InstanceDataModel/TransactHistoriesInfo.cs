using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class TransactHistoriesInfo : IEnumerable<TransactHistoryInfo>
    {

            private readonly IList<TransactHistoryInfo> _transactHistories;

            public TransactHistoryInfo this[int i] => _transactHistories[i];

            public void Add(TransactHistoryInfo hist)
            {
                _transactHistories.Add(hist);
            }

            public int Count
            {
                get
                {
                    return _transactHistories.Count;
                }
            }

            public TransactHistoriesInfo()
            {
                _transactHistories = new List<TransactHistoryInfo>();
            }
            public IEnumerator<TransactHistoryInfo> GetEnumerator()
            {
                return _transactHistories.GetEnumerator();
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }

            public bool Equals(TransactHistoriesInfo compareTo)
            {

                foreach (var currentItem in compareTo)
                {
                    if (!this.IsIn(currentItem))
                    {
                        return false;
                    }
                }

                return true;
            }

            public bool IsIn(TransactHistoryInfo histItem)
            {
                foreach (TransactHistoryInfo currentItem in _transactHistories)
                {
                    if (histItem.Equals(currentItem))
                    {
                        return true;
                    }
                }

                return false;
            }

            public IList<TransactHistoryInfo> Histories => _transactHistories;

            public bool IsStatusPresent(string status)
            {
                foreach (var hist in _transactHistories)
                {
                    if (hist.Status == status)
                    {
                        return true;
                    }

                    
                }
                return false;
        }
            
        }
    }
