using TodoApp;
using Xunit;

public class TodoListTests
{
    [Fact]
    public void Add() { var list = new TodoList(); list.Add(" task "); Assert.Equal("task", Assert.Single(list.GetAll())); }
    [Fact]
    public void Empty() { var list = new TodoList(); list.Add("  "); Assert.Equal(0, list.Size()); }
    [Fact]
    public void Remove() { var list = new TodoList(); list.Add("a"); Assert.False(list.Remove(-1)); Assert.True(list.Remove(0)); Assert.False(list.Remove(0)); }
    [Fact]
    public void Clear() { var list = new TodoList(); list.Add("a"); list.Clear(); Assert.Empty(list.GetAll()); }
    [Fact]
    public void Done() { var list = new TodoList(); list.Add("a"); Assert.True(list.Done(0)); Assert.Equal("[x] a", Assert.Single(list.GetAll())); Assert.False(list.Done(1)); }
    [Fact]
    public void Search() { var list = new TodoList(); list.Add("Homework"); list.Add("Shop"); Assert.Equal("Homework", Assert.Single(list.Search("home"))); }
}
