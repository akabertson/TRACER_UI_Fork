using UnityEngine;

namespace tracer
{
    //! Base class for all menu element views. A view only binds CONTENT
    //! (text, value, action, icon) of a MenuItem to its prefab. It never sets
    //! colors, fonts or layout values - that is the job of the Themed* components
    //! and the prefab itself.
    public abstract class MenuElementView : MonoBehaviour
    {
        //! Where child elements of this item are placed (containers only).
        public virtual Transform ChildRoot => transform;

        //! Called once right after instantiation.
        public abstract void Bind(MenuItem item, MenuViewDependencies dependencies);

        //! Views that subscribe to parameter events MUST unsubscribe here.
        //! Menus are destroyed and rebuilt every time they are opened.
        protected virtual void OnDestroy() { }
    }
}
