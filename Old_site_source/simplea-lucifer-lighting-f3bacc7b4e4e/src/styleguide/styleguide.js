

$(function() {

	// Build Table of Contents
	var tocHtml = "<ul>",
		nestLevel = 1;

	$('.sg-content .sg-heading').each(function(){
		var _this = this;
		
		if ((nestLevel == 1) && (!$(_this).hasClass('sg-section'))) {
			nestLevel = nestLevel + 1;
			tocHtml += "<li><ul>";
		}

		if ((nestLevel == 2) && ($(_this).hasClass('sg-section'))) {
			nestLevel = nestLevel - 1;
			tocHtml += "</ul></li>";
		}

		tocHtml += "<li><a href='#" + $(_this).attr('id') + "'>" + $(_this).text() + "</a></li>";
	});

	tocHtml += "</ul>";

	$('#tableOfContents').append(tocHtml);


	// Build the <pre> tag content

	$('.sg-example').each(function(){
		var _this = this;

		if ($(_this).hasClass('non-auto')) { return; }

		var sampleHtml = prettyLineBreak(htmlEncode($(_this).html().trim()));
		sampleHtml = sampleHtml.replace(/\s\s+/g, '\n');
		$(_this).parent().find('.sg-code').append("<pre>" + sampleHtml + "</pre>");
	});

	function prettyLineBreak(string) {
		return string.replace(/&lt;\/p&gt;/g, '&lt;/p&gt;<br/>').replace(/&lt;\/ul&gt;/g, '&lt;/ul&gt;<br />');
	}

	function htmlEncode(value){
	  //create a in-memory div, set it's inner text(which jQuery automatically encodes)
	  //then grab the encoded contents back out.  The div never exists on the page.
	  return $('<div/>').text(value).html();
	}
});