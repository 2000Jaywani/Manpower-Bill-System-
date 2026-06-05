using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Working_details
/// </summary>
public class Working_details
{
    DAL de = new DAL();
	public Working_details()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    //-----------insert query-----------------------------------------------------
    public int WorkingInsert(string compcode,string unit_name, string emp_code, string buttonClick, string sub_clientCode, string sub_clientName, string sub_unitCode, string sub_unitName, string taskName)//insert agrs
    {
        int res = 0;

        try
        {

            res = de.operation("insert into pay_employee_working_details ( `comp_code`,   `unit_name`, `emp_code`, `cur_date`, `button_click`, `sub_client_code`, `sub_client_name`, `sub_unit_code`, `sub_unit_name`, `task_name`, `unit_code`,`client_code`,`client_name`, `emp_name`, `grade_code`, `grade_name`, `department`) select '" + compcode + "',  '" + unit_name + "', '" + emp_code + "', now(), '" + buttonClick + "', '" + sub_clientCode + "', '" + sub_clientName + "', '" + sub_unitCode + "', '" + sub_unitName + "', '" + taskName + "', pay_employee_master.UNIT_CODE,pay_employee_master.client_code,client_name,emp_name,pay_grade_master.GRADE_CODE,pay_grade_master.GRADE_DESC,department_type FROM pay_employee_master INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_grade_master ON pay_employee_master.comp_code = pay_grade_master.comp_code AND pay_employee_master.GRADE_CODE = pay_grade_master.GRADE_CODE  where emp_code='" + emp_code + "'");//insert command
            return res;
        }
        catch
        {
            throw;
        }
        finally
        {
        }
    }
   

}