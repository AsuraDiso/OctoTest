using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Characters
{
    public class CharacterController : MonoBehaviour
    {
        [SerializeField] private CharactersView _view;
        [SerializeField] private float _updatePeriod;
        [SerializeField] private List<Character> _initialCharacters = new();
        
        private readonly ObservableCollection<Character> _characters = new();
        private CancellationTokenSource _tokenSource;

        private void Awake()
        {
            foreach (var character in _initialCharacters) 
                _characters.Add(character);
        }

        private void OnEnable()
        {
            _characters.CollectionChanged += HandleCollectionChanged;
            _tokenSource = new CancellationTokenSource();
            UpdateLoop(_tokenSource.Token).Forget();
        }

        private void OnDisable()
        {
            _characters.CollectionChanged -= HandleCollectionChanged;
            _tokenSource?.Cancel();
            _tokenSource?.Dispose();
        }

        private async UniTask UpdateLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                UpdateView();
                await UniTask.Delay(TimeSpan.FromSeconds(_updatePeriod), cancellationToken: token);
            }
        }

        private void UpdateView()
        {
            var totalValue = 0f;

            foreach (var character in _characters)
                totalValue += character.Value;

            SetViewText(_characters.Count, totalValue);
        }

        private void SetViewText(int count, float totalValue)
        {
            var avg = count > 0 ? totalValue / count : 0f;
            _view.SetText($"Characters: {count} Avg value: {avg}");
        }
        
        private void HandleCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
            => UpdateView();
    }
}