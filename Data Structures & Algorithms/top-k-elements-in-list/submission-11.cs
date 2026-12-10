public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {

        var list = nums.GroupBy(x=>x).
        OrderByDescending(x => x.Count())
        .Where( x => x.Count() >= 1).
        Select(x=> x.Key).Take(k).ToArray();
       // foreach(var x in list)
       // Console.WriteLine(x);
        return list;
        
    }   
}
