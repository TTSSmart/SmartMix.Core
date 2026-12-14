using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace BSU.UI.Base.Collections.ObjectModel
{
    /// <summary>
    /// Represents a dynamic data collection that provides notifications when items get added, removed, or when the whole list is refreshed and allows sorting.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    public class SortableObservableCollection<T> : ObservableCollection<T>
    {
        public SortableObservableCollection()
        {
        }

        public SortableObservableCollection(List<T> list): base(list)
        {
        }

        public SortableObservableCollection(IEnumerable<T> collection): base(collection)
        {
        }

        /// <summary>
        /// Sorts the items of the collection in ascending order according to a key.
        /// </summary>
        /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
        /// <param name="keySelector">A function to extract a key from an item.</param>
        public void Sort<TKey>(Func<T, TKey> keySelector)
        {
            ApplySort(Items.OrderBy(keySelector));
        }

        /// <summary>
        /// Sorts the items of the collection in ascending order according to a key.
        /// </summary>
        /// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector"/>.</typeparam>
        /// <param name="keySelector">A function to extract a key from an item.</param>
        /// <param name="comparer">An <see cref="IComparer{T}"/> to compare keys.</param>
        public void Sort<TKey>(Func<T, TKey> keySelector, IComparer<TKey> comparer)
        {
            ApplySort(Items.OrderBy(keySelector, comparer));
        }

        /// <summary>
        /// Moves the items of the collection so that their orders are the same as those of the items provided.
        /// </summary>
        /// <param name="ordered">An <see cref="IOrderedEnumerable{T}"/> to provide item orders.</param>
        public void Sort(IOrderedEnumerable<T> ordered)
        {
            ApplySort(ordered);
        }

        /// <summary>
        /// Moves the items of the collection so that their orders are the same as those of the items provided.
        /// </summary>
        /// <param name="ordered">An <see cref="IOrderedEnumerable{T}"/> to provide item orders.</param>
        public void Sort(List<T> ordered)
        {
            ApplySort(ordered);
        }

        /// <summary>
        /// Moves the items of the collection so that their orders are the same as those of the items provided.
        /// </summary>
        /// <param name="orderedItems">An <see cref="IEnumerable{T}"/> to provide item orders.</param>
        private void ApplySort(IEnumerable<T> orderedItems)
        {
            List<T> sortedItemsList = orderedItems.ToList();
            foreach (T item in sortedItemsList)
                Move(IndexOf(item), sortedItemsList.IndexOf(item));
        }
    }
}
