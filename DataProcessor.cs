using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Threading;

namespace TestSpace
{

	public sealed class DataProcessor{
	  private  DataProcessor _instance;
	  private static readonly object obj=new object();
	   private static readonly object processLock = new object();
	  private DataProcessor(){
	    
	  }
	  public static DataProcessor getInstance(){
	    if(_instance==null){
	      
	      if(lock(obj)){
	        _instance=new DataProcessor();
	      }
	    }
	    return _instance;
	  }
	   
    public Result[] ProcessData(DataObject[] dataObjects)
    {
        lock (_lock)
        {
            Thread.Sleep(1000); 
            return dataObjects.Select(d => new Result(d.Id)).ToArray();
        }
    }
	   
	 }
	}
	public class DataObject{
	  public int  Id{get;set;}
	  public DataObject(int id){
	    Id=id;
	  }
	 
	}
	public class ResultClass{
	  public int Id{get;set;}
	  public ResultClass(int id){
	    Id=id;
	  }
	}
	}
}
