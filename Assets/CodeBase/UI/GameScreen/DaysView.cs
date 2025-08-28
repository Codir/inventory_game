using CodeBase.DI;
using CodeBase.Systems.DaySystem;
using TMPro;
using UnityEngine;

namespace CodeBase.UI.GameScreen
{
    public class DaysView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _dayText;
        private IDayController _dayController;

        private string _dayTextFormat;

        private void Start()
        {
            _dayController = ServiceLocator.Instance.GetService<IDayController>();

            _dayTextFormat = _dayText.text;
            OnDayChanged(_dayController.CurrentDay);

            _dayController.OnDayChanged -= OnDayChanged;
            _dayController.OnDayChanged += OnDayChanged;
        }

        private void OnDestroy()
        {
            _dayController.OnDayChanged -= OnDayChanged;
        }

        private void OnDayChanged(int value)
        {
            _dayText.text = string.Format(_dayTextFormat, value);
        }
    }
}