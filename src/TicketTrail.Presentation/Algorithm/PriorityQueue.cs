using System;
using System.Collections.Generic;
using TicketTrail.Presentation.Models;

namespace TicketTrail.Presentation.Algorithm;

public class PriorityQueue<T>
{
    private readonly List<T> heap = new();
    private readonly Comparison<T> comparison;

    public PriorityQueue(Comparison<T> comparison)
    {
        this.comparison = comparison;
    }

    public int Count => this.heap.Count;

    public void Enqueue(T item)
    {
        this.heap.Add(item);
        this.HeapifyUp(this.heap.Count - 1);
    }

    public T Dequeue()
    {
        if (this.heap.Count == 0)
        {
            throw new InvalidOperationException("Queue is empty");
        }

        T root = this.heap[0];
        this.heap[0] = this.heap[^1];
        this.heap.RemoveAt(this.heap.Count - 1);
        this.HeapifyDown(0);

        return root;
    }

    private void HeapifyUp(int index)
    {
        while (index > 0)
        {
            int parent = (index - 1) / 2;
            if (this.comparison(this.heap[index], this.heap[parent]) >= 0)
            {
                break;
            }

            this.Swap(index, parent);
            index = parent;
        }
    }

    private void HeapifyDown(int index)
    {
        int lastIndex = this.heap.Count - 1;
        while (true)
        {
            int leftChild = (2 * index) + 1;
            int rightChild = (2 * index) + 2;
            int smallest = index;

            if (leftChild <= lastIndex && this.comparison(this.heap[leftChild], this.heap[smallest]) < 0)
            {
                smallest = leftChild;
            }

            if (rightChild <= lastIndex && this.comparison(this.heap[rightChild], this.heap[smallest]) < 0)
            {
                smallest = rightChild;
            }

            if (smallest == index)
            {
                break;
            }

            this.Swap(index, smallest);
            index = smallest;
        }
    }

    private void Swap(int i, int j)
    {
        (this.heap[i], this.heap[j]) = (this.heap[j], this.heap[i]);
    }
}