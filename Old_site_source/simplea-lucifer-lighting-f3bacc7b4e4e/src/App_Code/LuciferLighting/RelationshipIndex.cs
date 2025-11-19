using System;
using System.Data;
using System.Text;
using CMS.CMSHelper;
using CMS.DocumentEngine;
using CMS.EventLog;
using CMS.SiteProvider;
using CMS.SettingsProvider;
using CMS.GlobalHelper;
using CMS.IO;

using Lucene.Net.Index;
using Lucene.Net.Documents;

/// <summary>
/// Summary description for RelationshipIndex
/// </summary>
public class RelationshipIndex : ICustomSearchIndex
{
    /// <summary>
    /// Fills the index with content.
    /// </summary>
    /// <param name="srchInfo">Info object representing the search index</param>
    public void Rebuild(SearchIndexInfo srchInfo)
    {
        // Checks whether the index info object is defined.
        if (srchInfo != null)
        {
            // Gets an index writer object for the current index.
            IndexWriter iw = srchInfo.GetWriter(true);

            // Checks the whether writer is defined.
            if (iw != null)
            {
                try
                {
                    // Gets an info object of the index settings.
                    var sisi = srchInfo.IndexSettings.Items[SearchHelper.CUSTOM_INDEX_DATA];

                    // Gets the search path from the Index data field.
                    var path = Convert.ToString(sisi.GetValue("CustomData"));

                    // Create an instance of the Tree provider first
                    var tree = new TreeProvider(CMSContext.CurrentUser);

                    // Fill dataset with documents
                    DataSet documents = tree.SelectNodes(CMSContext.CurrentSiteName, sisi.Path, "", true, "Lucifer.ProductSurface;Lucifer.ProductRecessed;Lucifer.ProductPuk;Lucifer.ProductPathway;Lucifer.ProductLightStrip;Lucifer.LiteratureResource;Lucifer.Photometry;Lucifer.TechGuide");

                    if (!DataHelper.DataSourceIsEmpty(documents))
                    {
                        // Loop through all class types
                        foreach (DataTable table in documents.Tables)
                        {
                            // Loop through all documents    
                            foreach (DataRow documentRow in table.Rows)
                            {
                                // Create a new Tree node from the data row
                                TreeNode node = TreeNode.New(documentRow, documentRow[2].ToString(), tree);

                                // Create search document from node
                                var searchDocument = node.GetSearchDocument(srchInfo);

                                // If this is a Tech Guide or Photometry Document, find all products who are in a relationship with it
                                // Grab those products' model numbers and add it to the search index scope so you can search by model number
                                if (node.ClassName == "Lucifer.TechGuide" || node.ClassName == "Lucifer.Photometry")
                                {
                                    var relationshipName = node.ClassName == "Lucifer.TechGuide" ? "HasTechGuide" : "HasPhotometryDocument";

                                    // Find related documents
                                    DataSet relatedDocs = tree.SelectNodes(CMSContext.CurrentSiteName, "/%", "", true,
                                        "Lucifer.ProductSurface;Lucifer.ProductRecessed;Lucifer.ProductPuk;Lucifer.ProductPathway;Lucifer.ProductLightStrip",
                                        "", "", -1, true, node.NodeGUID, relationshipName, false);

                                    if (!DataHelper.DataSourceIsEmpty(relatedDocs))
                                    {
                                        var sb = new StringBuilder();
                                        
                                        // Loop through all class types
                                        foreach (DataTable relatedTable in relatedDocs.Tables)
                                        {
                                            // Loop through all documents    
                                            foreach (DataRow relatedRow in relatedTable.Rows)
                                            {
                                                // Create a new Tree node from the data row
                                                TreeNode relatedNode = TreeNode.New(relatedRow, relatedRow[2].ToString(), tree);
                                                sb.Append(String.Format("{0} {1} {2} {3} ", 
                                                    relatedNode["ModelNumberDom"], relatedNode["ModelNumberInt"], relatedNode["LegacyModelNumberDom"], relatedNode["LegacyModelNumberInt"]));
                                            }
                                        }

                                        // Add related documents' model numbers to search document so they'll be indexed too
                                        SearchHelper.AddField(searchDocument, SearchHelper.CONTENT_FIELD, sb.ToString(), true, true);   
                                    }
                                }

                                // Add it to the search index
                                iw.AddDocument(searchDocument);
                            }
                        }

                    }
                }

                // Logs any potential exceptions.
                catch (Exception ex)
                {
                    EventLogProvider.LogException("CustomTextFileIndex", "Rebuild", ex);
                }
                // Always close the index writer.
                finally
                {
                    iw.Close();
                }
            }
        }
    }
}