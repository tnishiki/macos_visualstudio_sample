using System;

using AppKit;
using Foundation;

namespace Slider
{
    public partial class ViewController : NSViewController
    {
        public Action ChangedCircularSliderValueCallback { get; set; }

        public ViewController(IntPtr handle) : base(handle)
        {
        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();

            // Do any additional setup after loading the view.
        }

        public override NSObject RepresentedObject
        {
            get
            {
                return base.RepresentedObject;
            }
            set
            {
                base.RepresentedObject = value;
                // Update the view, if already loaded.
            }
        }

        private double _CircularSliderValue;

        [Export("CircularSliderValue")]
        public double CircularSliderValue
        {
            get { return _CircularSliderValue; }
            set
            {
                WillChangeValue(nameof(CircularSliderValue));
                _CircularSliderValue = value;
                ChangedCircularSliderValueCallback?.Invoke();
                DidChangeValue(nameof(CircularSliderValue));
            }
        }

        partial void CircularSliderAction(Foundation.NSObject sender)
        {
            LevelIndicator.DoubleValue = CircularSlider.DoubleValue;
        }
    }
}
