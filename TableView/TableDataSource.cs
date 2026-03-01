using System;
using System.Collections.Generic;
using AppKit;
using Foundation;

namespace TableView
{
    public class TableDataDelegate : NSTableViewDelegate
    {
        const string CellIdentifier = "Datas";
        private TableDataSource DataSource { get; set; }

        public TableDataDelegate(TableDataSource dataSource)
        {
            DataSource = dataSource;
        }

        public override NSView GetViewForItem(NSTableView tableView, NSTableColumn tableColumn, nint row)
        {
            NSTextField view = (NSTextField)tableView.MakeView(CellIdentifier, this);

            if (view == null)
            {
                view = new NSTextField()
                {
                    Identifier = CellIdentifier,
                    BackgroundColor = NSColor.Clear,
                    Bordered = false,
                    Selectable = false,
                    Editable = false,
                };
            }

            int selectColumn = Array.IndexOf(tableView.TableColumns(), tableColumn);
            if (selectColumn >= 0 && (int)row < DataSource.Items.Count && selectColumn < DataSource.Items[(int)row].Count)
            {
                view.StringValue = DataSource.Items[(int)row][selectColumn];
            }
            else
            {
                view.StringValue = "";
            }

            return view;
        }
    }

    public class TableDataSource : NSTableViewDataSource
    {
        public List<List<string>> Items { get; set; }

        public TableDataSource()
        {
            Items = new List<List<string>>();
        }

        public override nint GetRowCount(NSTableView tableView)
        {
            return Items.Count;
        }

        public nint AddRows(List<string> data)
        {
            Items.Add(data);
            return Items.Count;
        }
    }
}
