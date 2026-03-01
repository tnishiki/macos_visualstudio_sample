using System;
using System.Collections;
using System.Collections.Generic;
using AppKit;
using Foundation;

namespace Browser
{
    public class TreeDataItem : NSObject, IEnumerable<TreeDataItem>
    {
        private string _Name { get; set; }
        private List<TreeDataItem> _Items { get; set; } = new List<TreeDataItem>();

        public event Action Clicked;
        internal void RaiseClickedEvent()
        {
            Clicked?.Invoke();
        }

        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        public TreeDataItem this[int index]
        {
            get { return _Items[index]; }
            set { _Items[index] = value; }
        }

        public int Count
        {
            get { return _Items.Count; }
        }

        public bool HasChildren
        {
            get { return (Count > 0); }
        }

        #region Iterator method
        public IEnumerator<TreeDataItem> GetEnumerator()
        {
            return _Items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return _Items.GetEnumerator();
        }
        #endregion

        #region Constructor
        public TreeDataItem()
        {
        }

        public TreeDataItem(string name)
        {
            _Name = name;
        }

        public TreeDataItem(string name, Action clicked)
        {
            _Name = name;
            Clicked = clicked;
        }
        #endregion

        #region AddItem
        public void AddItem(TreeDataItem data)
        {
            _Items.Add(data);
        }

        public void AddItem(string name)
        {
            _Items.Add(new TreeDataItem(name));
        }

        public void AddItem(string name, Action clicked)
        {
            _Items.Add(new TreeDataItem(name, clicked));
        }
        #endregion

        #region Insert
        public void Insert(int n, TreeDataItem item)
        {
            _Items.Insert(n, item);
        }
        #endregion

        #region RemoveItem
        public void RemoveItem(TreeDataItem item)
        {
            _Items.Remove(item);
        }

        public void RemoveItem(int n)
        {
            _Items.RemoveAt(n);
        }
        #endregion

        public void Clear()
        {
            _Items.Clear();
        }
    }
}
