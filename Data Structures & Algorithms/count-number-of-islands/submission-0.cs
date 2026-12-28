public class Solution {
    public int NumIslands(char[][] grid) {
        
    int[][] visited = new int[grid.Length][];

for (int i = 0; i < grid.Length; i++) {
    visited[i] = new int[grid[i].Length];
}
        int res=0;
        for(int i=0;i<grid.Length; i++){
            for(int j=0;j<grid[i].Length; j++){
                if(visited[i][j]==1 || grid[i][j]=='0'){
                    continue;
                }
                else{
                    res+=1;
                    Dfs(grid, i, j, visited);
                }
            }
        }

        return res;
        
    }

    void  Dfs(char[][] grid, int i, int j, int[][] visited){
        if(i<0 || i>=grid.Length || j<0 || j>=grid[0].Length || visited[i][j]==1 || grid[i][j]=='0')
        return;

        visited[i][j]=1;
        Dfs(grid, i+1, j, visited);
        Dfs(grid, i-1, j, visited);
        Dfs(grid, i, j+1, visited);
        Dfs(grid, i, j-1, visited);
    }
}
