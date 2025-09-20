using TestCoreApp.Data;
using TestCoreApp.Models;
using TestCoreApp.Repository.Base;

namespace TestCoreApp.Repository
{
	public class UnitOfWork : IUnitOfWork
	{
		public UnitOfWork(AppDbContext context) 
		{
			_Context = context;
			categories = new MainRepository<Category>(_Context);
			items = new MainRepository<Item>(_Context);
			employees = new EmpRepo(_Context);
		
		}

		private readonly AppDbContext _Context;

		public IRepository<Category> categories {get; private set;}

		public IRepository<Item> items { get; private set; }

		public IEmpRepo employees { get; private set; }

		public int CommitChanges()
		{
			return _Context.SaveChanges();
		}

		public void Dispose()
		{
			_Context.Dispose();
		}
	}
}
