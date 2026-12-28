<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="xml" indent="yes" encoding="utf-8"/>
  <xsl:template match="@*|node()"><xsl:copy><xsl:apply-templates select="@*|node()"/></xsl:copy></xsl:template>
  <xsl:template match="Culture[@is_main_culture='true']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name()!='start_point_position_x' and name()!='start_point_position_y']"/>
      <xsl:attribute name="start_point_position_x"><xsl:choose>
        <xsl:when test="@id='aserai'">555.08</xsl:when>
        <xsl:when test="@id='battania'">274.14</xsl:when>
        <xsl:when test="@id='empire'">686.48</xsl:when>
        <xsl:when test="@id='khuzait'">1457.53</xsl:when>
        <xsl:when test="@id='nord'">576.84</xsl:when>
        <xsl:when test="@id='sturgia'">1053.52</xsl:when>
        <xsl:when test="@id='vlandia'">328.52</xsl:when>
        <xsl:otherwise>686.48</xsl:otherwise>
      </xsl:choose></xsl:attribute>
      <xsl:attribute name="start_point_position_y"><xsl:choose>
        <xsl:when test="@id='aserai'">496.17</xsl:when>
        <xsl:when test="@id='battania'">890.39</xsl:when>
        <xsl:when test="@id='empire'">840.55</xsl:when>
        <xsl:when test="@id='khuzait'">509.31</xsl:when>
        <xsl:when test="@id='nord'">1133.64</xsl:when>
        <xsl:when test="@id='sturgia'">1180.39</xsl:when>
        <xsl:when test="@id='vlandia'">799.77</xsl:when>
        <xsl:otherwise>840.55</xsl:otherwise>
      </xsl:choose></xsl:attribute>
      <xsl:apply-templates select="node()"/>
    </xsl:copy>
  </xsl:template>
</xsl:stylesheet>
