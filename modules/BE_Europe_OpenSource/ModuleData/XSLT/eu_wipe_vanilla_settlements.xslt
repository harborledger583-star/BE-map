<?xml version="1.0" encoding="utf-8"?>
<!-- BE_Europe_OpenSource v2.9.5: Clear vanilla Calradia settlements.
     In CampaignStoryMode, preserve tutorial_training_field and relocate onto verified flat European WALK_LAND meadow
     (948.270, 712.750), H=3.58m, slope=0.3 deg, 4.7u NNW of village_ES3_2 (Irenopolis), 18.6u clear of Balkan cliffs. -->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="xml" indent="yes" encoding="utf-8"/>
  <xsl:template match="@*|node()">
    <xsl:copy><xsl:apply-templates select="@*|node()"/></xsl:copy>
  </xsl:template>
  <xsl:template match="Settlement[@id='tutorial_training_field']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name()!='posX' and name()!='posY' and name()!='gate_posX' and name()!='gate_posY']"/>
      <xsl:attribute name="posX">948.270</xsl:attribute>
      <xsl:attribute name="posY">712.750</xsl:attribute>
      <xsl:attribute name="gate_posX">948.270</xsl:attribute>
      <xsl:attribute name="gate_posY">712.750</xsl:attribute>
      <xsl:apply-templates select="node()"/>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Settlement[@id!='tutorial_training_field']"/>
</xsl:stylesheet>
