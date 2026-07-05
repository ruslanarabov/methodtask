
#region Asan
// 1. Asan
// Parametr olaraq string qəbul edən və sözdəki sait hərflərin sayını return edən metod
// yazın. Nümunə: Salam -> 2.
// string Vowel(string word)
// {
//     int result = 0;
//     foreach (var VARIABLE in word)
//     {
//         if (VARIABLE == 'a' || VARIABLE == 'e' || VARIABLE == 'i' || VARIABLE == 'o' || VARIABLE == 'u')
//         {
//             result++;
//         }
//     }
//     return result.ToString();
// }
// Console.WriteLine(Vowel(Console.ReadLine().ToLower()));
#endregion

#region Asan-orta
// 2. Asan-Orta
// Parametr olaraq string qəbul edən və söz palindromdursa true, əks halda false
// qaytaran metod yazın.
// string Palidrom(string str)
// {
//     for(int i = 0; i < str.Length / 2; i++)
//     {
//         if (str[i] != str[str.Length - 1 - i])
//         {
//             return "False";
//         }
//     }
//     return "True";
// }
// Console.WriteLine(Palidrom(Console.ReadLine().ToLower()));
#endregion

#region Orta
// 3. Orta
// Parametr olaraq int[] qəbul edən metod yazın. Massiv artan ardıcıllıqla düzülübsə true,
// əks halda false qaytarsın.
// bool BigArray(int[] array)
// {
//     for (int i  = 0; i < array.Length - 1; i++)
//     {
//         if (array[i] > array[i + 1])
//             return false;
//     }
//     return true;
// }
// Console.WriteLine(BigArray(new int[] { 1, 2, 6, 4, 5 }));

#endregion

#region Orta
// 4. Orta
// Parametr olaraq int[] qəbul edən və massivdəki ikinci ən böyük elementi return edən
// metod yazın. Sort() istifadə etməyin.
// int SecondBigNum(int[] nums)
// {
//    int
//    foreach (var numbers in nums)
//    {
//       if(nums[nums.Length - 1] > max)
//          max = nums[nums.Length - 1];
//       if(nums[nums.Length - 1] < min)
//          min = nums[nums.Length - 1];
//    }
//    return min;
// }
// Console.WriteLine(SecondBigNum(new []{ 1, 2, 3, 4, 5, 6 }));
#endregion

#region Cetin
// 5. Çətin
// bool AreArraysEqual(int[] array1, int[] array2) metodunu yazın. İki massiv tam
//     eynidirsə true, əks halda false qaytarsın. Hazır metodlardan istifadə etmək olmaz.
// bool AreArraysEqual(int[] array1, int[] array2)
// {
//     if (array1.Length != array2.Length)
//         return false;
//     for (int i = 0; i < array1.Length; i++)
//     {
//         if (array1[i] != array2[i])
//             return false;
//     }
//     return true;
// }
//
// Console.WriteLine(AreArraysEqual(new int[] { 1, 2, 3 }, new int[] { 1, 2, 6 }));

#endregion