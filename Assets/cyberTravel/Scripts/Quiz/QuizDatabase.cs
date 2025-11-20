using System.Collections.Generic;
using UnityEngine;

    [CreateAssetMenu (fileName = "QuizDatabase", menuName = "Quiz/Database")]
    public class QuizDatabase: ScriptableObject
    
    {
        public List<Question> questions;

    }

