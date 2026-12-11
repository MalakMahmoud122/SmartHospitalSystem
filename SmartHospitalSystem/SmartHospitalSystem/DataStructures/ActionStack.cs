
using System;
using SmartHospitalSystem.Models;

namespace SmartHospitalSystem.DataStructures
{
    public class ActionStack
    {
        private MedicalAction top;
        private int count;

        public ActionStack()
        {
            top = null;
            count = 0;
        }

        public bool IsEmpty => top == null;
        public int Count => count;

        public void Push(MedicalAction action)
        {
            if (action == null) return;

            action.Next = top;
            top = action;
            count++;
        }

        public MedicalAction Pop()
        {
            if (IsEmpty) return null;

            MedicalAction poppedAction = top;
            top = top.Next;
            poppedAction.Next = null;
            count--;

            return poppedAction;
        }

        public MedicalAction Peek()
        {
            return top;
        }

        public MedicalAction[] GetHistory()
        {
            MedicalAction[] historyArray = new MedicalAction[count];
            MedicalAction current = top;
            int i = 0;

            while (current != null)
            {
                historyArray[i] = current;
                current = current.Next;
                i++;
            }

            return historyArray;
        }
    }
}