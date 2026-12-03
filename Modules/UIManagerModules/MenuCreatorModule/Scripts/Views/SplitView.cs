using UnityEngine;

namespace tracer
{
    //! View for HSPLIT and VSPLIT items. Contains NO layout logic (the layout group
    //! is part of the prefab). Only attaches the generic click action if the item has one.
    public class SplitView : MenuElementView
    {
        public override void Bind(MenuItem item, MenuViewDependencies dependencies)
        {
            switch (item.genericActionType)
            {
                case MenuItem.GenericActionEnum.ONCLICK:
                    gameObject.AddComponent<GenericMenuClickListener>().InitListener(item.genericMenuAction);
                    break;
            }
        }
    }
}
