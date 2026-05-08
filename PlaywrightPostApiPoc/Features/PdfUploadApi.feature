Feature: PDF Upload API

  Scenario: Upload a PDF file to database
	Given User prepares a PDF file
	When User sends POST API request with PDF
	Then Validate mocked upload response