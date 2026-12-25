class Solution {

    public String encode(List<String> strs) {
        if(strs.size()==0)
        return "";
       strs.replaceAll(s->s.replace("","₹"));
      String delimiter = String.valueOf((char)257);
       var concatStr = String.join(delimiter, strs);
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
