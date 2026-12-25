class Solution {

    public String encode(List<String> strs) {
        if(strs.size()==0)
        return "";
       List<String>strsNew= new ArrayList<>();
       for(var i: strs){
        if(i.equals("")){ 
            strsNew.add("₹");
        }
        else
        strsNew.add(i);
       }
      String delimiter = String.valueOf((char)257);
       var concatStr = String.join(delimiter, strsNew);
       return concatStr;

    }

    public List<String> decode(String str) {
        if(str.equals(""))
        return new ArrayList<>();
      String delimiter = String.valueOf((char)257);
      var temp = Arrays.asList(str.split(delimiter));
      System.out.println(temp);
      temp.replaceAll(s-> s.replace("₹", ""));
      System.out.println(temp);
      return temp;
    }
}
