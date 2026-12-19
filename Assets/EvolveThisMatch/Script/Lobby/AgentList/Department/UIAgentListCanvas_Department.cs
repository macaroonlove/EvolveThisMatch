using System.Collections.Generic;

namespace EvolveThisMatch.Lobby
{
    public class UIAgentListCanvas_Department : UIAgentListCanvas<UIAgentListItem_Department>
    {
        private void Start()
        {
            ChangeFilterOrder(2);

            _agentListItems[0].SelectItem();
        }

        internal void Show(List<int> deployList)
        {
            foreach (var item in _agentListItems)
            {
                // 이미 배치된 유닛이면 잠금
                if (deployList.Contains(item.template.id))
                {
                    item.Lock();
                }
                else
                {
                    item.UnLock();
                }
            }
        }
    }
}