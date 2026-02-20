using System;
using System.Text;
using System.Collections.Generic;
using System.Data;

namespace XYcms.Model
{
	//xy_article_tag	
	public class article_tag
	{

		/// <summary>
		/// id
		/// </summary>
		public Guid id { get; set; }

		/// <summary>
		/// 站点ID
		/// </summary>
		public int site_id { get; set; }

		/// <summary>
		/// 频道ID
		/// </summary>
		public int channel_id { get; set; }

		/// <summary>
		/// 文章ID
		/// </summary>
		public int article_id { get; set; }

		/// <summary>
		/// 标签
		/// </summary>
		public string tag { get; set; }

	}
}

