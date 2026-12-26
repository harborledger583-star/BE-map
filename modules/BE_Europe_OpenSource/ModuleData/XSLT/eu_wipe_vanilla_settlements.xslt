<?xml version="1.0" encoding="utf-8"?>
<!-- BE_Europe_OpenSource v1.0.0: Clear vanilla Calradia settlements.
     In CampaignStoryMode, preserve tutorial_training_field and relocate onto verified European WALK_LAND plain
     (951.562, 701.438), z=4.368m, 8.56u from village_ES3_2 (Irenopolis). -->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="xml" indent="yes" encoding="utf-8"/>
  <xsl:template match="@*|node()">
    <xsl:copy><xsl:apply-templates select="@*|node()"/></xsl:copy>
  </xsl:template>
  <xsl:template match="Settlement[@id='tutorial_training_field']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name()!='posX' and name()!='posY' and name()!='gate_posX' and name()!='gate_posY']"/>
      <xsl:attribute name="posX">951.562</xsl:attribute>
      <xsl:attribute name="posY">701.438</xsl:attribute>
      <xsl:attribute name="gate_posX">951.562</xsl:attribute>
      <xsl:attribute name="gate_posY">701.438</xsl:attribute>
      <xsl:apply-templates select="node()"/>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Settlement[@id!='tutorial_training_field']"/>
</xsl:stylesheet>
